using ECommerceProject.Data;
using ECommerceProject.Models;
using ECommerceProject.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceProject.Controllers
{
    public class ProduitController : Controller
    {
        private readonly IProductService _productService;
        private readonly IPanierService _panierService;
        private readonly ApplicationDbContext _context;

        public ProduitController(IProductService productService, IPanierService panierService, ApplicationDbContext context)
        {
            _productService = productService;
            _panierService = panierService;
            _context = context;
        }

        // Afficher tous les produits
        [HttpGet]
        public async Task<IActionResult> Produits(int? categorieId, int page = 1, int pageSize = 4)
        {
            var tousLesProduits = categorieId.HasValue
                ? await _productService.GetProduitsByCategorieAsync(categorieId.Value)
                : await _productService.GetAllProduitsAsync();

            int totalItems = tousLesProduits.Count;
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var produitsPage = tousLesProduits
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Categories = await _productService.GetAllCategoriesAsync();
            ViewBag.SelectedCategorie = categorieId;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(produitsPage);
        }


        // Détails d'un produit
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var produit = await _productService.GetProduitByIdAsync(id);
            if (produit == null)
                return NotFound();

            return View(produit);
        }

        // Rechercher des produits
        [HttpPost]
        public async Task<IActionResult> Search(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return RedirectToAction("Produits");

            var produits = await _productService.SearchProduitsAsync(searchTerm);
            ViewBag.SearchTerm = searchTerm;
            ViewBag.Categories = await _productService.GetAllCategoriesAsync();

            return View("Produits", produits);
        }

        // Ajouter un produit au panier
        [HttpPost]
        public async Task<IActionResult> AddToCart(int produitId, int quantite, int formatId)
        {
            // 1. Vérifier si utilisateur est connecté
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // 2. Vérifier produit existe
            var produit = await _context.Produits.FindAsync(produitId);
            if (produit == null) return NotFound();

            // 3. Vérifier Format
            if (formatId == 0)
            {
                // Fallback : essayer de prendre le premier format disponible
                var defaultFormat = await _context.FormatProduits
                    .FirstOrDefaultAsync(f => f.IdProduit == produitId);
                
                if (defaultFormat != null)
                {
                    formatId = defaultFormat.IdFormat;
                }
                else
                {
                    TempData["Error"] = "Veuillez choisir un format valide.";
                    return RedirectToAction("Details", new { id = produitId });
                }
            }

            var format = await _context.FormatProduits.FindAsync(formatId);
            if (format == null || format.IdProduit != produitId)
            {
                TempData["Error"] = "Format invalide.";
                return RedirectToAction("Details", new { id = produitId });
            }

            // 4. Vérifier Règles (Stock / PDF)
            if (format.TypeFormat == "PDF")
            {
                if (quantite != 1) { quantite = 1; } // Force 1 for PDF
                // No stock check needed for PDF typically, or check if we want infinite
            }
            else
            {
                // Physique
                if (quantite <= 0 || quantite > format.Stock)
                {
                    TempData["Error"] = "Stock insuffisant pour ce format.";
                    return RedirectToAction("Details", new { id = produitId });
                }
            }

            // 5. Obtenir ou créer panier
            var panier = await _context.Paniers
                .FirstOrDefaultAsync(p => p.IdUtilisateur == userId);

            if (panier == null)
            {
                panier = new Panier
                {
                    IdUtilisateur = (int)userId,
                    DateCreation = DateTime.Now,
                    PrixTotal = 0
                };
                _context.Paniers.Add(panier);
                await _context.SaveChangesAsync();
            }

            // 6. Gestion Ligne Panier (Check existing Line with SAME Format)
            var lignePanier = await _context.LignesPaniers
                .FirstOrDefaultAsync(lp => lp.IdPanier == panier.IdPanier && lp.IdProduit == produitId && lp.IdFormatProduit == formatId);

            if (lignePanier != null)
            {
                // Verify new quantity vs stock logic if physical
                if (format.TypeFormat != "PDF")
                {
                     if (lignePanier.Quantite + quantite > format.Stock)
                     {
                         TempData["Error"] = "Stock insuffisant (déjà " + lignePanier.Quantite + " dans le panier).";
                         return RedirectToAction("Details", new { id = produitId });
                     }
                }
                
                // For PDF, we usually don't add more quantity, just say "Already in cart"
                if (format.TypeFormat == "PDF")
                {
                     TempData["Error"] = "Ce livre numérique est déjà dans votre panier.";
                     return RedirectToAction("Details", new { id = produitId });
                }

                lignePanier.Quantite += quantite;
            }
            else
            {
                // Check stock for NEW physical line
                if (format.TypeFormat != "PDF" && quantite > format.Stock)
                {
                    TempData["Error"] = "Stock insuffisant pour ce format.";
                    return RedirectToAction("Details", new { id = produitId });
                }

                lignePanier = new LignePanier
                {
                    IdPanier = panier.IdPanier,
                    IdProduit = produitId,
                    IdFormatProduit = formatId,
                    Quantite = quantite
                };
                _context.LignesPaniers.Add(lignePanier);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = $"{produit.NomProduit} ({format.TypeFormat}) ajouté au panier avec succès !";
            return RedirectToAction("Index", "Panier");
        }

        // Action AJAX pour obtenir les formats d'un produit
        [HttpGet]
        public async Task<IActionResult> GetFormats(int id)
        {
            var produit = await _context.Produits
                .Include(p => p.Formats)
                .FirstOrDefaultAsync(p => p.IdProduit == id);

            if (produit == null) return NotFound();

            var data = new
            {
                produit.IdProduit,
                produit.NomProduit,
                Formats = produit.Formats.Select(f => new
                {
                    f.IdFormat,
                    f.TypeFormat,
                    f.Stock,
                    PrixTotal = produit.PrixProduit + f.PrixSupplementaire
                })
            };

            return Json(data);
        }

    }
}
