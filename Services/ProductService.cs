using ECommerceProject.Data;
using ECommerceProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceProject.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Produit>> GetAllProduitsAsync()
        {
            return await _context.Produits
                .Include(p => p.Categorie)
                .Include(p => p.Formats)
                .ToListAsync();
        }

        public async Task<Produit?> GetProduitByIdAsync(int id)
        {
            return await _context.Produits
                .Include(p => p.Categorie)
                .Include(p => p.Formats)
                .FirstOrDefaultAsync(p => p.IdProduit == id);
        }

        public async Task<List<Produit>> GetProduitsByCategorieAsync(int categorieId)
        {
            return await _context.Produits
                .Where(p => p.IdCategorie == categorieId)
                .Include(p => p.Categorie)
                .Include(p => p.Formats)
                .ToListAsync();
        }

        public async Task<List<Produit>> SearchProduitsAsync(string searchTerm)
        {
            return await _context.Produits
                .Where(p => p.NomProduit.Contains(searchTerm) ||
                           (p.DescriptionProduit != null && p.DescriptionProduit.Contains(searchTerm)))
                .Include(p => p.Categorie)
                .Include(p => p.Formats)
                .ToListAsync();
        }

        public async Task<Produit> CreateProduitAsync(Produit produit)
        {
            _context.Produits.Add(produit);
            await _context.SaveChangesAsync();
            return produit;
        }

        public async Task<Produit> UpdateProduitAsync(Produit produit)
        {
            _context.Produits.Update(produit);
            await _context.SaveChangesAsync();
            return produit;
        }

        public async Task<bool> DeleteProduitAsync(int id)
        {
            var produit = await _context.Produits.FindAsync(id);
            if (produit == null)
                return false;

            _context.Produits.Remove(produit);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Categorie>> GetAllCategoriesAsync()
        {
            return await _context.Categories.ToListAsync();
        }
    }
}
