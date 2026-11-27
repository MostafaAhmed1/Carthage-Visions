using ECommerceApp.Application.Dtos;

namespace ECommerceApp.Application.Interfaces;

public interface IDirectTransferService
{
    Task<DirectTransferProofDto> SubmitProofAsync(CreateDirectTransferProofDto dto);
    Task<DirectTransferProofDto> GetProofByOrderIdAsync(Guid orderId);
    Task<List<DirectTransferProofDto>> GetPendingProofsAsync();
    Task<DirectTransferProofDto> VerifyProofAsync(Guid proofId, bool isApproved, string? adminNotes = null);
    Task<List<WalletAddressDto>> GetActiveWalletAddressesAsync();
    
    // إدارة المحافظ
    Task<List<WalletAddressDto>> GetAllWalletAddressesAsync();
    Task<WalletAddressDto> CreateWalletAddressAsync(CreateWalletAddressDto dto);
    Task<WalletAddressDto> UpdateWalletAddressAsync(UpdateWalletAddressDto dto);
    Task<bool> DeleteWalletAddressAsync(Guid id);
}
