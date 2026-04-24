using Microsoft.EntityFrameworkCore;
using GestionStationnement.Models;

namespace GestionStationnement.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Vehicule> Vehicules { get; set; }
        public DbSet<SessionStationnement> SessionStationnements { get; set; }
        public DbSet<AuditModification> AuditModifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Vehicule
            modelBuilder.Entity<Vehicule>(entity =>
            {
                entity.ToTable("vehicules");
                entity.HasKey(v => v.VehiculeId);
                entity.Property(v => v.VehiculeId).HasColumnName("vehicule_id");
            });

            // Configure SessionStationnement
            modelBuilder.Entity<SessionStationnement>(entity =>
            {
                entity.ToTable("session_stationnement");
                entity.HasKey(s => s.SessionId);
                entity.Property(s => s.SessionId).HasColumnName("session_id");
                
                entity.HasOne(s => s.Vehicule)
                      .WithMany(v => v.Sessions)
                      .HasForeignKey(s => s.VehiculeId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure AuditModification
            modelBuilder.Entity<AuditModification>(entity =>
            {
                entity.ToTable("audit_modification");
                entity.HasKey(a => a.AuditId);
                entity.Property(a => a.AuditId).HasColumnName("audit_id");
                
                entity.HasOne(a => a.Session)
                      .WithMany(s => s.AuditModifications)
                      .HasForeignKey(a => a.SessionId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
