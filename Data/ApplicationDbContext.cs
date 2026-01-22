using Microsoft.EntityFrameworkCore;
using GestionProjets.Models;

namespace GestionProjets.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Projet> Projets { get; set; }
        public DbSet<Tache> Taches { get; set; }
        public DbSet<MembreEquipe> Membres { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration Projet
            modelBuilder.Entity<Projet>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Nom).IsRequired().HasMaxLength(100);
                entity.Property(p => p.DateDebut).IsRequired();
                entity.Property(p => p.Budget).HasColumnType("decimal(10,2)");
                
                // Relation avec ChefProjet
                entity.HasOne(p => p.ChefProjet)
                    .WithMany(m => m.ProjetsGeres)
                    .HasForeignKey(p => p.ChefProjetId)
                    .OnDelete(DeleteBehavior.SetNull);

                // Index pour performance
                entity.HasIndex(p => p.Statut);
                entity.HasIndex(p => p.DateDebut);
            });

            // Configuration Tache
            modelBuilder.Entity<Tache>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Titre).IsRequired().HasMaxLength(200);
                
                // Relation avec Projet (cascade delete)
                entity.HasOne(t => t.Projet)
                    .WithMany(p => p.Taches)
                    .HasForeignKey(t => t.ProjetId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Relation avec Membre
                entity.HasOne(t => t.Membre)
                    .WithMany(m => m.TachesAssignees)
                    .HasForeignKey(t => t.MembreId)
                    .OnDelete(DeleteBehavior.SetNull);

                // Index
                entity.HasIndex(t => t.ProjetId);
                entity.HasIndex(t => t.MembreId);
                entity.HasIndex(t => t.DateEcheance);
            });

            // Configuration MembreEquipe
            modelBuilder.Entity<MembreEquipe>(entity =>
            {
                entity.HasKey(m => m.Id);
                entity.Property(m => m.Nom).IsRequired().HasMaxLength(50);
                entity.Property(m => m.Prenom).IsRequired().HasMaxLength(50);
                entity.Property(m => m.Email).IsRequired().HasMaxLength(100);
                
                // Email unique
                entity.HasIndex(m => m.Email).IsUnique();
            });

            // Données de seed (optionnel)
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Membres
            modelBuilder.Entity<MembreEquipe>().HasData(
                new MembreEquipe 
                { 
                    Id = 1, 
                    Nom = "Alami", 
                    Prenom = "Ahmed", 
                    Email = "ahmed.alami@example.com",
                    Poste = "Chef de projet",
                    EstActif = true,
                    DateEmbauche = new DateTime(2020, 1, 15)
                },
                new MembreEquipe 
                { 
                    Id = 2, 
                    Nom = "Benali", 
                    Prenom = "Fatima", 
                    Email = "fatima.benali@example.com",
                    Poste = "Développeur Full Stack",
                    EstActif = true,
                    DateEmbauche = new DateTime(2021, 3, 10)
                }
            );
        }
    }
}