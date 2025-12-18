using ECommerceProject.Data;
using ECommerceProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceProject.Services
{
    public class CommandeService : ICommandeService
    {
        private readonly ApplicationDbContext _context;
        private readonly IPanierService _panierService;

        public CommandeService(ApplicationDbContext context, IPanierService panierService)
        {
            _context = context;
            _panierService = panierService;
        }

        public async Task<Commande> CreateCommandeAsync(int userId, int? adresseId)
        {
            var panier = await _panierService.GetPanierByUserIdAsync(userId);
            if (panier.LignesPaniers.Count == 0)
                throw new Exception("Le panier est vide");

            // Générer un numéro de commande unique
            var numeroCommande = "CMD" + DateTime.Now.Ticks;

            var commande = new Commande
            {
                NumeroCommande = numeroCommande,
                IdUtilisateur = userId,
                IdAdresse = adresseId,
                PrixTotal = panier.PrixTotal,
                DateCommande = DateTime.Now,
                StatutCommande = "En préparation"
            };

            // Copier les articles du panier vers la commande
            foreach (var lignePanier in panier.LignesPaniers)
            {
                var format = lignePanier.FormatProduit;
                var prixUnit = lignePanier.Produit.PrixProduit + (format?.PrixSupplementaire ?? 0);

                var ligneCommande = new LigneCommande
                {
                    IdProduit = lignePanier.IdProduit,
                    Quantite = lignePanier.Quantite,
                    FormatDetails = format?.TypeFormat ?? "Standard", // Snapshot
                    PrixUnitaire = prixUnit
                };
                commande.LignesCommandes.Add(ligneCommande);

                // Diminuer le stock si Physique
                if (format != null && format.TypeFormat != "PDF")
                {
                    format.Stock -= lignePanier.Quantite;
                    _context.FormatProduits.Update(format); // Explicit update
                }
            }

            _context.Commandes.Add(commande);

            // Vider le panier après la création de la commande
            await _panierService.ClearPanierAsync(panier.IdPanier);

            await _context.SaveChangesAsync();
            return commande;
        }

        public async Task<Commande?> GetCommandeByIdAsync(int id)
        {
            return await _context.Commandes
                .Include(c => c.Utilisateur)
                .Include(c => c.Adresse)
                .Include(c => c.LignesCommandes)
                    .ThenInclude(lc => lc.Produit)
                .FirstOrDefaultAsync(c => c.IdCommande == id);
        }

        public async Task<List<Commande>> GetCommandesByUserAsync(int userId)
        {
            return await _context.Commandes
                .Where(c => c.IdUtilisateur == userId)
                .Include(c => c.Adresse)
                .Include(c => c.LignesCommandes)
                    .ThenInclude(lc => lc.Produit)
                .OrderByDescending(c => c.DateCommande)
                .ToListAsync();
        }

        public async Task<Commande> UpdateStatutAsync(int commandeId, string newStatut)
        {
            var commande = await _context.Commandes.FindAsync(commandeId);
            if (commande == null)
                throw new Exception("Commande non trouvée");

            commande.StatutCommande = newStatut;
            await _context.SaveChangesAsync();
            return commande;
        }

        public async Task<bool> DeleteCommandeAsync(int id)
        {
            var commande = await _context.Commandes.FindAsync(id);
            if (commande == null)
                return false;

            _context.Commandes.Remove(commande);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
