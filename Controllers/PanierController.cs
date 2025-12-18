using ECommerceProject.Data;
using ECommerceProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceProject.Controllers
{
    public class PanierController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PanierController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Vérifier si connecté
        private int? GetUserId() => HttpContext.Session.GetInt32("UserId");

        private IActionResult? CheckAuth()
        {
            if (GetUserId() == null)
                return RedirectToAction("Login", "Account");
            return null;
        }

        // ===== AFFICHAGE PANIER =====
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var authCheck = CheckAuth();
            if (authCheck != null) return authCheck;

            var userId = GetUserId();
            var panier = await _context.Paniers
                .Include(p => p.LignesPaniers)
                .ThenInclude(lp => lp.Produit)
                .Include(p => p.LignesPaniers)
                .ThenInclude(lp => lp.FormatProduit) // Include Format
                .FirstOrDefaultAsync(p => p.IdUtilisateur == userId);

            if (panier == null)
            {
                panier = new Panier
                {
                    IdUtilisateur = userId!.Value,
                    DateCreation = DateTime.Now,
                    PrixTotal = 0,
                    LignesPaniers = new List<LignePanier>()
                };
            }

            return View(panier);
        }

        // ===== MODIFIER QUANTITÉ =====
        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int lignePanierId, int quantite)
        {
            var authCheck = CheckAuth();
            if (authCheck != null) return authCheck;

            var lignePanier = await _context.LignesPaniers
                .Include(lp => lp.Produit)
                .Include(lp => lp.FormatProduit)
                .FirstOrDefaultAsync(lp => lp.IdLignePanier == lignePanierId);

            if (lignePanier == null)
                return NotFound();

            if (quantite <= 0)
                return await RemoveItem(lignePanierId);

            // Validation Stock Format
            if (lignePanier.FormatProduit != null)
            {
                if (lignePanier.FormatProduit.TypeFormat == "PDF")
                {
                    // PDF locked to 1
                    lignePanier.Quantite = 1;
                }
                else
                {
                    // Check physical stock
                     lignePanier.Quantite = Math.Min(quantite, lignePanier.FormatProduit.Stock);
                }
            }
            else
            {
                 // Fallback if no format (legacy?)
                 lignePanier.Quantite = quantite;
            }
            
            _context.LignesPaniers.Update(lignePanier);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Quantité mise à jour";
            return RedirectToAction("Index");
        }

        // ===== SUPPRIMER ARTICLE =====
        [HttpPost]
        public async Task<IActionResult> RemoveItem(int lignePanierId)
        {
            var authCheck = CheckAuth();
            if (authCheck != null) return authCheck;

            var lignePanier = await _context.LignesPaniers.FindAsync(lignePanierId);
            if (lignePanier != null)
            {
                _context.LignesPaniers.Remove(lignePanier);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Article supprimé du panier";
            }

            return RedirectToAction("Index");
        }

        // ===== VIDER PANIER =====
        [HttpPost]
        public async Task<IActionResult> Clear()
        {
            var authCheck = CheckAuth();
            if (authCheck != null) return authCheck;

            var userId = GetUserId();
            var panier = await _context.Paniers
                .Include(p => p.LignesPaniers)
                .FirstOrDefaultAsync(p => p.IdUtilisateur == userId);

            if (panier != null)
            {
                _context.LignesPaniers.RemoveRange(panier.LignesPaniers);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Panier vidé";
            }

            return RedirectToAction("Index");
        }
    }
}
