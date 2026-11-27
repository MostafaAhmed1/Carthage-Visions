using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Settings;
using Microsoft.AspNetCore.Components.Forms;

namespace ECommerceApp.WebSite.Services.Payments;

public interface IDirectTransferClientService
{
    Task<Result<DirectTransferProofDto>> SubmitProofAsync(CreateDirectTransferProofDto dto, CreateImageDto imageFile);
    Task<Result<DirectTransferProofDto>> GetProofByOrderIdAsync(Guid orderId);
    Task<Result<List<DirectTransferProofDto>>> GetPendingProofsAsync();
    Task<Result<DirectTransferProofDto>> VerifyProofAsync(Guid proofId, bool isApproved, string? adminNotes = null);
    Task<Result<List<WalletAddressDto>>> GetActiveWalletAddressesAsync();
    
    // إدارة المحافظ
    Task<Result<List<WalletAddressDto>>> GetAllWalletAddressesAsync();
    Task<Result<WalletAddressDto>> CreateWalletAddressAsync(CreateWalletAddressDto dto);
    Task<Result<WalletAddressDto>> UpdateWalletAddressAsync(UpdateWalletAddressDto dto);
    Task<Result<bool>> DeleteWalletAddressAsync(Guid id);
}