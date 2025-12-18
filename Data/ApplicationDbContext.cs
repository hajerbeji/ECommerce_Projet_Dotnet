using ECommerceProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceProject.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // DbSets pour toutes les entités
        public DbSet<Utilisateur> Utilisateurs { get; set; }

        public DbSet<Categorie> Categories { get; set; }
        public DbSet<Produit> Produits { get; set; }
        public DbSet<FormatProduit> FormatProduits { get; set; }

        public DbSet<Adresse> Adresses { get; set; }

        public DbSet<Panier> Paniers { get; set; }
        public DbSet<LignePanier> LignesPaniers { get; set; }

        public DbSet<Commande> Commandes { get; set; }
        public DbSet<LigneCommande> LignesCommandes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Configuration de la relation Utilisateur - Commande (1 à N)
            modelBuilder.Entity<Commande>()
                .HasOne(c => c.Utilisateur)
                .WithMany(u => u.Commandes)
                .HasForeignKey(c => c.IdUtilisateur)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuration de la relation Utilisateur - Panier (1 à N)
            modelBuilder.Entity<Panier>()
                .HasOne(p => p.Utilisateur)
                .WithMany(u => u.Paniers)
                .HasForeignKey(p => p.IdUtilisateur)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuration de la relation Categorie - Produit (1 à N)
            modelBuilder.Entity<Produit>()
                .HasOne(p => p.Categorie)
                .WithMany(c => c.Produits)
                .HasForeignKey(p => p.IdCategorie)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuration de la relation Adresse - Commande (1 à N)
            modelBuilder.Entity<Commande>()
                .HasOne(c => c.Adresse)
                .WithMany(a => a.Commandes)
                .HasForeignKey(c => c.IdAdresse)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuration de la relation Panier - LignePanier (1 à N)
            modelBuilder.Entity<LignePanier>()
                .HasOne(lp => lp.Panier)
                .WithMany(p => p.LignesPaniers)
                .HasForeignKey(lp => lp.IdPanier)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuration de la relation Produit - LignePanier (1 à N)
            modelBuilder.Entity<LignePanier>()
                .HasOne(lp => lp.Produit)
                .WithMany(p => p.LignesPaniers)
                .HasForeignKey(lp => lp.IdProduit)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuration de la relation Commande - LigneCommande (1 à N)
            modelBuilder.Entity<LigneCommande>()
                .HasOne(lc => lc.Commande)
                .WithMany(c => c.LignesCommandes)
                .HasForeignKey(lc => lc.IdCommande)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuration de la relation Produit - LigneCommande (1 à N)
            modelBuilder.Entity<LigneCommande>()
                .HasOne(lc => lc.Produit)
                .WithMany(p => p.LignesCommandes)
                .HasForeignKey(lc => lc.IdProduit)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuration des précisions décimales
            modelBuilder.Entity<Produit>()
                .Property(p => p.PrixProduit)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Panier>()
                .Property(p => p.PrixTotal)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Commande>()
                .Property(c => c.PrixTotal)
                .HasPrecision(10, 2);


            // Index pour améliorer les performances
            modelBuilder.Entity<Utilisateur>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Produit>()
                .HasIndex(p => p.NomProduit);

            modelBuilder.Entity<Commande>()
                .HasIndex(c => c.NumeroCommande)
                .IsUnique();
        }
    }
}
