using ECommerceProject.Data;
using ECommerceProject.Models;
using ECommerceProject.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceProject.Controllers
{
    public class CommandeController : Controller
    {
        private readonly ICommandeService _commandeService;
        private readonly IPanierService _panierService;
        private readonly ApplicationDbContext _context;

        public CommandeController(ICommandeService commandeService, IPanierService panierService, ApplicationDbContext context)
        {
            _commandeService = commandeService;
            _panierService = panierService;
            _context = context;
        }

        // Afficher les commandes de l'utilisateur
        [HttpGet]
        public async Task<IActionResult> MesCommandes()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var commandes = await _commandeService.GetCommandesByUserAsync(userId.Value);
            return View(commandes);
        }

        // Détails d'une commande
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var commande = await _commandeService.GetCommandeByIdAsync(id);
            if (commande == null)
                return NotFound();

            return View(commande);
        }

        // Création d'une commande (formulaire d'adresse)
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var panier = await _panierService.GetPanierByUserIdAsync(userId.Value);
            if (panier == null || !panier.LignesPaniers.Any())
                return RedirectToAction("Index", "Panier");

            bool isPdfOnly = panier.LignesPaniers.All(lp => lp.FormatProduit?.TypeFormat == "PDF");
            ViewBag.IsPdfOnly = isPdfOnly;

            return View();
        }

        // Créer une commande
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Rue,Ville,CodePostal,Pays")] Adresse adresse)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var panier = await _panierService.GetPanierByUserIdAsync(userId.Value);
            if (panier == null || !panier.LignesPaniers.Any())
            {
                ModelState.AddModelError("", "Votre panier est vide");
                return View(adresse);
            }

            bool isPdfOnly = panier.LignesPaniers.All(lp => lp.FormatProduit?.TypeFormat == "PDF");

            if (isPdfOnly)
            {
                // Ignorer la validation de l'adresse pour les PDF
                ModelState.Remove("Rue");
                ModelState.Remove("Ville");
                ModelState.Remove("CodePostal");
                ModelState.Remove("Pays");
                
                // Si le modèle est valide (hors adresse)
                try 
                {
                    var commande = await _commandeService.CreateCommandeAsync(userId.Value, null);
                    return RedirectToAction("Details", new { id = commande.IdCommande });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                    return View(adresse);
                }
            }

            // Cas normal (Produits physiques)
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Adresses.Add(adresse);
                    await _context.SaveChangesAsync();
                    var commande = await _commandeService.CreateCommandeAsync(userId.Value, adresse.IdAdresse);
                    return RedirectToAction("Details", new { id = commande.IdCommande });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            return View(adresse);
        }

    }
}
