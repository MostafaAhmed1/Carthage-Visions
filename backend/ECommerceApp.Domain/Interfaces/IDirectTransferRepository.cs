using ECommerceApp.Domain.Entities;

namespace ECommerceApp.Domain.Interfaces
{
    public interface IDirectTransferRepository : IGenericRepository<DirectTransferProof>
    {
        /// <summary>
        /// Retrieves a direct transfer proof by its associated order ID.
        /// </summary>
        /// <param name="orderId">The ID of the order associated with the direct transfer proof.</param>
        /// <returns>A task that represents the asynchronous operation, containing the direct transfer proof if found.</returns>
        Task<DirectTransferProof?> GetProofByOrderIdAsync(Guid orderId);
        
        /// <summary>
        /// Checks if a direct transfer proof exists for a given order ID.
        /// </summary>
        /// <param name="orderId">The ID of the order to check.</param>
        /// <returns>A task that represents the asynchronous operation, containing true if the proof exists, otherwise false.</returns>
        Task<bool> ExistsByOrderIdAsync(Guid orderId);

        /// <summary>
        /// Retrieves all pending direct transfer proofs.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation, containing a list of pending direct transfer proofs.</returns>
        Task<List<DirectTransferProof?>> GetPendingProofsAsync();

    }
}