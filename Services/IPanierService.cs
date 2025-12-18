using ECommerceProject.Models;

namespace ECommerceProject.Services
{
    public interface IPanierService
    {
        Task<Panier> GetPanierByUserIdAsync(int userId);
        Task<Panier> AddToPanierAsync(int userId, int produitId, int quantite);
        Task<bool> RemoveFromPanierAsync(int lignePanierId);
        Task<bool> UpdateQuantityAsync(int lignePanierId, int newQuantity);
        Task<Panier?> ClearPanierAsync(int panierId);
        Task<decimal> CalculateTotalAsync(int panierId);
    }
}
