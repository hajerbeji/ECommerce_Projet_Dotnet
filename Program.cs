using ECommerceProject.Data;
using ECommerceProject.Services;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null)
    ));

// Services
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IPanierService, PanierService>();
builder.Services.AddScoped<ICommandeService, CommandeService>();

// ===== SESSIONS =====
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Autres services (DbContext, etc.)



var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession(); // Important: must be after UseRouting
app.UseAuthorization();

// Auto-update Database Schema (Migration Replacement) - REMOVED since we use SSMS
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    var db = services.GetRequiredService<ApplicationDbContext>();
    try
    {
        if (db.Database.CanConnect())
        {
            var conn = db.Database.GetDbConnection();
            logger.LogInformation($"Connexion réussie ! Serveur: {conn.DataSource}, Base: {conn.Database}");
            
            var catCount = db.Categories.Count();
            var productCount = db.Produits.Count();
            logger.LogInformation($"Données trouvées - Catégories: {catCount}, Produits: {productCount}");

            if (catCount == 0 && productCount == 0)
            {
                logger.LogWarning("ATTENTION: La base de données semble vide. Assurez-vous d'avoir exécuté le script SQL fourni dans SSMS.");
            }
        }
        else
        {
            logger.LogError($"Impossible de se connecter à la base de données. Vérifiez la chaîne de connexion: {builder.Configuration.GetConnectionString("DefaultConnection")}");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Erreur lors du test de connexion à la base de données.");
    }
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "admin",
    pattern: "admin/{controller=Admin}/{action=ListeProduits}/{id?}");

app.Run();
