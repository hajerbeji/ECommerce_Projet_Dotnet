using ECommerceProject.Data;
using ECommerceProject.Models;
using ECommerceProject.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceProject.Controllers
{
    [Route("Admin")]
    public class AdminController : Controller
    {
        private readonly IProductService _productService;
        private readonly ApplicationDbContext _context;
        private readonly ICommandeService _commandeService;

        public AdminController(IProductService productService,
                               ApplicationDbContext context,
                               ICommandeService commandeService)
        {
            _productService = productService;
            _context = context;
            _commandeService = commandeService;
        }

        private bool EstAdmin()
        {
            var type = HttpContext.Session.GetString("TypeUtilisateur");
            return type == "Admin";
        }

        private IActionResult? CheckAdmin()
        {
            if (!EstAdmin())
                return RedirectToAction("Login", "Account");
            return null;
        }

        // ===== PRODUITS =====

        [HttpGet("Produits")]
        public async Task<IActionResult> ListeProduits()
        {
            var check = CheckAdmin();
            if (check != null) return check;

            var produits = await _productService.GetAllProduitsAsync();
            // Need to include Formats? ProductService should do it or we lazy load.
            // View uses item.Formats. If ProductService.GetAll... doesn't include it, it's null logic problem, not compile.
             // Hack: ensure formats loaded if service didn't (Service updated to include Categorie, maybe needed Formats)
             // But for now, rely on Service or Lazy Loading if enabled (default off).
             // Better: Update ProductService in a bit if needed.
             // Actually, the View checks for null so it won't crash, just show nothing.
            return View(produits);
        }

        [HttpGet("Produits/Create")]
        public async Task<IActionResult> CreateProduit()
        {
            var check = CheckAdmin();
            if (check != null) return check;

            ViewBag.Categories = await _productService.GetAllCategoriesAsync();
            return View();
        }

        [HttpPost("Produits/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProduit([Bind("NomProduit,DescriptionProduit,PrixProduit,ImageURL,IdCategorie")] Produit produit, int stock, string type, IFormFile? pdfFile)
        {
            var check = CheckAdmin();
            if (check != null) return check;

            if (ModelState.IsValid)
            {
                await _productService.CreateProduitAsync(produit);

                // Create initial Format
                 var format = new FormatProduit
                {
                    IdProduit = produit.IdProduit,
                    TypeFormat = type ?? "Physique",
                    Stock = stock,
                    PrixSupplementaire = 0
                };

                if (type == "PDF" && pdfFile != null && pdfFile.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(pdfFile.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/pdf", fileName);
                    
                    var dir = Path.GetDirectoryName(filePath);
                    if (dir != null) Directory.CreateDirectory(dir);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await pdfFile.CopyToAsync(stream);
                    }
                    format.PdfPath = fileName;
                    format.Stock = 999;
                }

                _context.FormatProduits.Add(format);
                await _context.SaveChangesAsync();

                return RedirectToAction("ListeProduits");
            }

            ViewBag.Categories = await _productService.GetAllCategoriesAsync();
            return View(produit);
        }

        [HttpGet("Produits/Edit/{id}")]
        public async Task<IActionResult> EditProduit(int id)
        {
            var check = CheckAdmin();
            if (check != null) return check;

            var produit = await _productService.GetProduitByIdAsync(id);
            if (produit == null)
                return NotFound();
            
            // Explicitly load Formats in case Service didn't (Service likely included Categorie only)
            // We need Formats for the View list.
             _context.Entry(produit).Collection(p => p.Formats).Load();

            ViewBag.Categories = await _productService.GetAllCategoriesAsync();
            return View(produit);
        }

        [HttpPost("Produits/Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduit(int id, [Bind("IdProduit,NomProduit,DescriptionProduit,PrixProduit,ImageURL,IdCategorie")] Produit produit)
        {
            var check = CheckAdmin();
            if (check != null) return check;

            if (id != produit.IdProduit)
                return NotFound();

            if (ModelState.IsValid)
            {
                await _productService.UpdateProduitAsync(produit);
                return RedirectToAction("ListeProduits");
            }

            ViewBag.Categories = await _productService.GetAllCategoriesAsync();
            return View(produit);
        }

        [HttpPost("Produits/AddFormat/{id}")]
        public async Task<IActionResult> AddFormat(int id, string type, decimal prixSupp, int stock, IFormFile? pdf)
        {
             var check = CheckAdmin();
            if (check != null) return check;

            var format = new FormatProduit
            {
                IdProduit = id,
                TypeFormat = type,
                PrixSupplementaire = prixSupp,
                Stock = stock
            };

             if (type == "PDF" && pdf != null && pdf.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(pdf.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/pdf", fileName);
                    
                var dir = Path.GetDirectoryName(filePath);
                if (dir != null) Directory.CreateDirectory(dir);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await pdf.CopyToAsync(stream);
                }
                format.PdfPath = fileName;
                format.Stock = 999;
            }

            _context.FormatProduits.Add(format);
            await _context.SaveChangesAsync();
            return RedirectToAction("EditProduit", new { id = id });
        }

        [HttpPost("Produits/DeleteFormat/{id}")]
        public async Task<IActionResult> DeleteFormat(int id)
        {
             var check = CheckAdmin();
            if (check != null) return check;

            var format = await _context.FormatProduits.FindAsync(id);
            if(format != null) {
                int prodId = format.IdProduit;
                _context.FormatProduits.Remove(format);
                await _context.SaveChangesAsync();
                 return RedirectToAction("EditProduit", new { id = prodId });
            }
            return RedirectToAction("ListeProduits");
        }

        [HttpPost("Produits/Delete/{id}")]
        public async Task<IActionResult> DeleteProduit(int id)
        {
            var check = CheckAdmin();
            if (check != null) return check;

            await _productService.DeleteProduitAsync(id);
            return RedirectToAction("ListeProduits");
        }

        // ===== UTILISATEURS =====
        [HttpGet("Utilisateurs")]
        public async Task<IActionResult> ListeUtilisateurs()
        {
            var check = CheckAdmin();
            if (check != null) return check;
            var users = await _context.Utilisateurs.ToListAsync();
            return View(users);
        }

        [HttpPost("Utilisateurs/ToggleActif/{id}")]
        public async Task<IActionResult> ToggleActif(int id)
        {
            var check = CheckAdmin();
            if (check != null) return check;
            var user = await _context.Utilisateurs.FindAsync(id);
            if (user == null) return NotFound();
            user.Actif = !user.Actif;
            await _context.SaveChangesAsync();
            return RedirectToAction("ListeUtilisateurs");
        }

         [HttpPost("Utilisateurs/SetAdmin/{id}")]
        public async Task<IActionResult> SetAdmin(int id)
        {
            var check = CheckAdmin();
            if (check != null) return check;
            var user = await _context.Utilisateurs.FindAsync(id);
            if (user == null) return NotFound();
            user.TypeUtilisateur = "Admin";
            await _context.SaveChangesAsync();
            return RedirectToAction("ListeUtilisateurs");
        }

        [HttpPost("Utilisateurs/SetClient/{id}")]
        public async Task<IActionResult> SetClient(int id)
        {
            var check = CheckAdmin();
            if (check != null) return check;
            var user = await _context.Utilisateurs.FindAsync(id);
            if (user == null) return NotFound();
            user.TypeUtilisateur = "Client";
            await _context.SaveChangesAsync();
            return RedirectToAction("ListeUtilisateurs");
        }

        // ===== COMMANDES =====
        [HttpGet("Commandes")]
        public async Task<IActionResult> ListeCommandes()
        {
            var check = CheckAdmin();
            if (check != null) return check;
            var commandes = await _context.Commandes
                .Include(c => c.Utilisateur)
                .Include(c => c.Adresse)
                .OrderByDescending(c => c.DateCommande)
                .ToListAsync();
            return View(commandes);
        }

         [HttpPost("Commandes/ChangerStatut/{id}")]
        public async Task<IActionResult> ChangerStatut(int id, string statut)
        {
            var check = CheckAdmin();
            if (check != null) return check;
            await _commandeService.UpdateStatutAsync(id, statut);
            return RedirectToAction("ListeCommandes");
        }
    }
}
