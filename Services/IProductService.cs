using ECommerceProject.Models;

namespace ECommerceProject.Services
{
    public interface IProductService
    {
        Task<List<Produit>> GetAllProduitsAsync();
        Task<Produit?> GetProduitByIdAsync(int id);
        Task<List<Produit>> GetProduitsByCategorieAsync(int categorieId);
        Task<List<Produit>> SearchProduitsAsync(string searchTerm);
        Task<Produit> CreateProduitAsync(Produit produit);
        Task<Produit> UpdateProduitAsync(Produit produit);
        Task<bool> DeleteProduitAsync(int id);
        Task<List<Categorie>> GetAllCategoriesAsync();
    }
}
