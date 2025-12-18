using ECommerceProject.Models;

namespace ECommerceProject.Services
{
    public interface ICommandeService
    {
        Task<Commande> CreateCommandeAsync(int userId, int? adresseId);
        Task<Commande?> GetCommandeByIdAsync(int id);
        Task<List<Commande>> GetCommandesByUserAsync(int userId);
        Task<Commande> UpdateStatutAsync(int commandeId, string newStatut);
        Task<bool> DeleteCommandeAsync(int id);
    }
}
