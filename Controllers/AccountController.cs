using ECommerceProject.Data;
using ECommerceProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography; // Unused but common
using System.Text;

namespace ECommerceProject.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==================== INSCRIPTION ====================

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (await _context.Utilisateurs.AnyAsync(u => u.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Cet email est déjà utilisé");
                return View(model);
            }

            var utilisateur = new Utilisateur
            {
                NomUtilisateur = model.NomUtilisateur,
                PrenomUtilisateur = model.PrenomUtilisateur,
                Email = model.Email,
                MotDePasse = BCrypt.Net.BCrypt.HashPassword(model.MotDePasse),
                DateInscription = DateTime.Now,
                TypeUtilisateur = "Client",
                Actif = true
            };

            _context.Utilisateurs.Add(utilisateur);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Compte créé avec succès! Connectez-vous.";
            return RedirectToAction("Login");
        }


        // ==================== CONNEXION ====================

        [HttpGet]
        public IActionResult Login(string message = "")
        {
            ViewBag.Message = message;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var utilisateur = await _context.Utilisateurs
                .FirstOrDefaultAsync(u => u.Email == model.Email);

            if (utilisateur == null)
            {
                ModelState.AddModelError("Email", "Email ou mot de passe incorrect");
                return View(model);
            }

            if (!BCrypt.Net.BCrypt.Verify(model.MotDePasse, utilisateur.MotDePasse))
            {
                ModelState.AddModelError("MotDePasse", "Email ou mot de passe incorrect");
                return View(model);
            }

            if (!utilisateur.Actif)
            {
                ModelState.AddModelError("Email", "Compte désactivé");
                return View(model);
            }

            HttpContext.Session.SetInt32("UserId", utilisateur.IdUtilisateur);
            HttpContext.Session.SetString("UserName", $"{utilisateur.PrenomUtilisateur} {utilisateur.NomUtilisateur}");
            HttpContext.Session.SetString("TypeUtilisateur", utilisateur.TypeUtilisateur);

            return RedirectToAction("Index", "Home");
        }


        // ==================== DÉCONNEXION ====================

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // ==================== PROFIL ====================

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login");

            var utilisateur = await _context.Utilisateurs.FindAsync(userId);
            return View(utilisateur);
        }

        [HttpPost]
        public async Task<IActionResult> Profile(Utilisateur model)
        {
             var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login");

            var utilisateur = await _context.Utilisateurs.FindAsync(userId);
            if (utilisateur == null)
                return NotFound();

            // Note: validation might fail on Password/Email if not re-submitted, so we usually use a ViewModel or ignore errors
            // For now, simpler update:
            utilisateur.NomUtilisateur = model.NomUtilisateur;
            utilisateur.PrenomUtilisateur = model.PrenomUtilisateur;
            utilisateur.Telephone = model.Telephone;

            _context.Utilisateurs.Update(utilisateur);
            await _context.SaveChangesAsync();

            HttpContext.Session.SetString("UserName", $"{utilisateur.PrenomUtilisateur} {utilisateur.NomUtilisateur}");

            TempData["Success"] = "Profil mis à jour avec succès.";
            return RedirectToAction("Profile");
        }

        // ==================== COMMANDES ====================
        [HttpGet]
        public async Task<IActionResult> MesCommandes()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login");

            var commandes = await _context.Commandes
                .Where(c => c.IdUtilisateur == userId)
                .Include(c => c.LignesCommandes)
                    .ThenInclude(lc => lc.Produit)
                .OrderByDescending(c => c.DateCommande)
                .ToListAsync();

            return View(commandes);
        }

        // ==================== BIBLIOTHÈQUE NUMÉRIQUE ====================
        [HttpGet]
        public async Task<IActionResult> Bibliotheque()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login");

            // Logic: Find validated orders containing PDF items
            var items = await _context.LignesCommandes
                .Include(lc => lc.Commande)
                .Include(lc => lc.Produit)
                    .ThenInclude(p => p.Formats)
                .Where(lc => lc.Commande.IdUtilisateur == userId && 
                             (lc.Commande.StatutCommande == "Validée" || lc.Commande.StatutCommande == "Livrée") &&
                             (lc.FormatDetails == "PDF"))
                .ToListAsync();

            var books = items
                .GroupBy(lc => lc.IdProduit)
                .Select(g => g.First())
                .Select(lc => new 
                {
                    lc.Produit,
                    // Find PDF Path
                    PdfPath = lc.Produit.Formats.FirstOrDefault(f => f.TypeFormat == "PDF")?.PdfPath
                })
                .Where(x => !string.IsNullOrEmpty(x.PdfPath))
                .Select(x => x.Produit)
                .ToList();

            return View(books);
        }

        [HttpGet]
        public async Task<IActionResult> DownloadPdf(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login");

            var hasPurchased = await _context.Commandes
                .AnyAsync(c => c.IdUtilisateur == userId && 
                              (c.StatutCommande == "Validée" || c.StatutCommande == "Livrée" || c.StatutCommande == "Terminée") &&
                              c.LignesCommandes.Any(lc => lc.IdProduit == id && lc.FormatDetails == "PDF"));

            if (!hasPurchased)
            {
                TempData["Error"] = "Vous ne possédez pas ce livre.";
                return RedirectToAction("Bibliotheque");
            }

            var produit = await _context.Produits
                .Include(p => p.Formats)
                .FirstOrDefaultAsync(p => p.IdProduit == id);

            if (produit == null) return NotFound();

            var path = produit.Formats.FirstOrDefault(f => f.TypeFormat == "PDF")?.PdfPath;

            if (string.IsNullOrEmpty(path)) return NotFound("Fichier PDF non trouvé.");

            // Construct full path
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/pdf", path);
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("Fichier introuvable sur le serveur.");
            }

            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            return File(fileBytes, "application/pdf", produit.NomProduit + ".pdf");
        }

        [HttpGet]
        public async Task<IActionResult> ViewPdf(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login");

            var hasPurchased = await _context.Commandes
                .AnyAsync(c => c.IdUtilisateur == userId && 
                              (c.StatutCommande == "Validée" || c.StatutCommande == "Livrée") &&
                              c.LignesCommandes.Any(lc => lc.IdProduit == id && lc.FormatDetails == "PDF"));

            if (!hasPurchased)
            {
                return Forbid();
            }

            var produit = await _context.Produits
                .Include(p => p.Formats)
                .FirstOrDefaultAsync(p => p.IdProduit == id);

            if (produit == null) return NotFound();

            var path = produit.Formats.FirstOrDefault(f => f.TypeFormat == "PDF")?.PdfPath;
            if (string.IsNullOrEmpty(path)) return NotFound();

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/pdf", path);
            if (!System.IO.File.Exists(filePath)) return NotFound();

            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            return File(fileBytes, "application/pdf"); // Sans nom de fichier pour ouvrir dans le navigateur
        }
    }
}
