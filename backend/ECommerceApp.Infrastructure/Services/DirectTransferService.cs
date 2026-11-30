using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Interfaces;
using ECommerceApp.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace ECommerceApp.Infrastructure.Services;

public class DirectTransferService : IDirectTransferService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IImageStorageService _imageStorageService;
    private readonly IEmailService _emailService;
    private readonly ILogger<DirectTransferService> _logger;

    public DirectTransferService(
        IUnitOfWork unitOfWork,
        IImageStorageService imageStorageService,
        IEmailService emailService,
        ILogger<DirectTransferService> logger)
    {
        _unitOfWork = unitOfWork;
        _imageStorageService = imageStorageService;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<DirectTransferProofDto> SubmitProofAsync(CreateDirectTransferProofDto dto)
    {
        try
        {
            // رفع صورة إثبات التحويل
            var imagePath = await _imageStorageService.SaveImageAsync(dto.ImageFile.FileContent, "transfer-proofs" + dto.ImageFile.FileName);

            var proof = new DirectTransferProof
            {
                OrderId = dto.OrderId,
                Amount = dto.Amount,
                ProofImagePath = imagePath,
                CustomerNotes = dto.CustomerNotes == null? string.Empty : dto.CustomerNotes,
                Status = PaymentStatus.Pending,
                SubmittedAt = DateTime.UtcNow,
                WalletId = dto.WalletId,
                UserId = dto.UserId.HasValue? dto.UserId.Value : Guid.Empty,
            };

            await _unitOfWork.DirectTransfers.AddAsync(proof);
            await _unitOfWork.SaveChangesAsync();
            await NotifyProofSubmittedAsync(proof.OrderId, proof.Amount);

            return MapToDto(proof);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error submitting direct transfer proof for order {OrderId}", dto.OrderId);
            throw;
        }
    }

    public async Task<DirectTransferProofDto> GetProofByOrderIdAsync(Guid orderId)
    {
        var proof = await _unitOfWork.DirectTransfers
            .GetProofByOrderIdAsync(orderId);
        
        return proof != null ? MapToDto(proof) : null;
    }

    public async Task<List<DirectTransferProofDto>> GetPendingProofsAsync()
    {
        var proofs = await _unitOfWork.DirectTransfers.GetPendingProofsAsync();
        
        return proofs.Select(MapToDto).ToList();
    }

    public async Task<DirectTransferProofDto> VerifyProofAsync(Guid proofId, bool isApproved, string? adminNotes = null)
    {
        var proof = await _unitOfWork.DirectTransfers.GetByIdAsync(proofId);
        
        if (proof == null)
            throw new ArgumentException("إثبات التحويل غير موجود");

        proof.Status = isApproved ? PaymentStatus.Completed : PaymentStatus.Failed;
        proof.VerifiedAt = DateTime.UtcNow;
        proof.AdminNotes = adminNotes;

        var payment = await _unitOfWork.Payments.GetFirstOrDefaultAsync(p => p.OrderId == proof.OrderId);
        if (payment == null)
        {
            payment = new Payment
            {
                Id = Guid.NewGuid(),
                OrderId = proof.OrderId,
                Amount = proof.Amount,
                Status = isApproved ? PaymentStatus.Completed : PaymentStatus.Failed,
                Method = PaymentMethod.DirectTransfer,
                Currency = "OMR",
                ProcessedAt = DateTime.UtcNow,
                TransactionId = "DRT-" + proof.OrderId.ToString()
            };

            await _unitOfWork.Payments.AddAsync(payment);
        }
        else
        {
            payment.Status = isApproved ? PaymentStatus.Completed : PaymentStatus.Failed;
            payment.ProcessedAt = DateTime.UtcNow;

            await _unitOfWork.Payments.UpdateAsync(payment);
        }

        var order= await _unitOfWork.Orders.GetByIdAsync(proof.OrderId);
        if (order == null)
            throw new ArgumentException("الطلب غير موجود");

        order.Status = isApproved ? OrderStatus.Processing : OrderStatus.PaymentFailed;

        await _unitOfWork.Orders.UpdateAsync(order);
        await _unitOfWork.DirectTransfers.UpdateAsync(proof);
        await _unitOfWork.SaveChangesAsync();
        await NotifyProofOutcomeAsync(proof.OrderId, proof.Amount, isApproved, adminNotes);

        return MapToDto(proof);
    }

    public async Task<List<WalletAddressDto>> GetActiveWalletAddressesAsync()
    {
        var activeWallets = await _unitOfWork.DirectTransferWallets.GetAllAsync(w => w.IsActive);
        return activeWallets
            .Select(w => new WalletAddressDto
            {
                Id = w.Id,
                Name = w.Name,
                Address = w.Address,
                IsActive = w.IsActive
            }).ToList();
    }

    public async Task<List<WalletAddressDto>> GetAllWalletAddressesAsync()
    {
        var allWallets = await _unitOfWork.DirectTransferWallets.GetAllAsync();
        return allWallets
            .Select(w => new WalletAddressDto
            {
                Id = w.Id,
                Name = w.Name,
                Address = w.Address,
                IsActive = w.IsActive
            }).ToList();
    }

    public async Task<WalletAddressDto> CreateWalletAddressAsync(CreateWalletAddressDto dto)
    {
        var newWallet = new DirectTransferWallet
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Address = dto.Address,
            IsActive = dto.IsActive
        };

        await _unitOfWork.DirectTransferWallets.AddAsync(newWallet);
        await _unitOfWork.SaveChangesAsync();

        return new WalletAddressDto
        {
            Id = newWallet.Id,
            Name = newWallet.Name,
            Address = newWallet.Address,
            IsActive = newWallet.IsActive
        };
    }

    public async Task<WalletAddressDto> UpdateWalletAddressAsync(UpdateWalletAddressDto dto)
    {
        var wallet = await _unitOfWork.DirectTransferWallets.GetFirstOrDefaultAsync(w => w.Id == dto.Id);
        if (wallet == null)
            throw new ArgumentException("المحفظة غير موجودة");

        wallet.Name = dto.Name;
        wallet.Address = dto.Address;
        wallet.IsActive = dto.IsActive;
        
        await _unitOfWork.DirectTransferWallets.UpdateAsync(wallet);
        await _unitOfWork.SaveChangesAsync();

        return new WalletAddressDto
        {
            Id = wallet.Id,
            Name = wallet.Name,
            Address = wallet.Address,
            IsActive = wallet.IsActive
        };
    }

    public async Task<bool> DeleteWalletAddressAsync(Guid id)
    {
        var wallet = await _unitOfWork.DirectTransferWallets.GetByIdAsync(id);

        if (wallet == null)
            return false;

        await _unitOfWork.DirectTransferWallets.DeleteAsync(wallet);
        await _unitOfWork.SaveChangesAsync();
        
        return true;
    }

    private async Task<(string OrderNumber, string CustomerName, string? CustomerEmail)> GetOrderContextAsync(Guid orderId)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
        var orderNumber = string.IsNullOrWhiteSpace(order?.OrderNumber) ? orderId.ToString() : order!.OrderNumber;
        var user = order != null ? await _unitOfWork.Users.GetByIdAsync(order.UserId) : null;
        var customerName = string.IsNullOrWhiteSpace(user?.FirstName) ? "العميل" : user!.FirstName;
        return (orderNumber, customerName, user?.Email);
    }

    private async Task NotifyProofSubmittedAsync(Guid orderId, decimal amount)
    {
        try
        {
            var context = await GetOrderContextAsync(orderId);
            await _emailService.SendDirectTransferProofNotificationToAdminAsync(
                context.OrderNumber, context.CustomerName, amount);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Direct-transfer proof notification failed for order {OrderId}", orderId);
        }
    }

    private async Task NotifyProofOutcomeAsync(Guid orderId, decimal amount, bool approved, string? adminNotes)
    {
        try
        {
            var context = await GetOrderContextAsync(orderId);
            if (approved)
            {
                if (!string.IsNullOrWhiteSpace(context.CustomerEmail))
                {
                    await _emailService.SendPaymentConfirmationEmailAsync(
                        context.CustomerEmail, context.CustomerName, context.OrderNumber, amount, PaymentMethod.DirectTransfer);
                }

                await _emailService.SendPaymentNotificationToAdminAsync(
                    context.OrderNumber, context.CustomerName, amount, PaymentMethod.DirectTransfer, $"DRT-{orderId}");
            }
            else
            {
                var reason = string.IsNullOrWhiteSpace(adminNotes) ? "لم تتم الموافقة على إثبات التحويل" : adminNotes;
                if (!string.IsNullOrWhiteSpace(context.CustomerEmail))
                {
                    await _emailService.SendPaymentFailedEmailAsync(
                        context.CustomerEmail, context.CustomerName, context.OrderNumber, reason);
                }

                await _emailService.SendPaymentFailureNotificationToAdminAsync(
                    context.OrderNumber, context.CustomerName, reason);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Direct-transfer outcome notification failed for order {OrderId}", orderId);
        }
    }

    private DirectTransferProofDto MapToDto(DirectTransferProof proof)
    {
        return new DirectTransferProofDto
        {
            Id = proof.Id,
            OrderId = proof.OrderId,
            WalletName = proof.Wallet?.Name,
            WalletAddress = proof.Wallet?.Address,
            UserName = proof.User?.FirstName,
            UserPhone = proof.User?.PhoneNumber,
            UserEmail = proof.User?.Email,
            Amount = proof.Amount,
            ProofImagePath = proof.ProofImagePath,
            CustomerNotes = proof.CustomerNotes,
            Status = proof.Status,
            SubmittedAt = proof.SubmittedAt,
            VerifiedAt = proof.VerifiedAt,
            AdminNotes = proof.AdminNotes,
            OrderNumber = proof.Order?.OrderNumber
        };
    }
}