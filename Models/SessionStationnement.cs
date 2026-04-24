using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionStationnement.Models
{
    public class SessionStationnement
    {
        [Key]
        public int SessionId { get; set; }

        [Required]
        [ForeignKey("Vehicule")]
        [Column("vehicule_id")]
        public int VehiculeId { get; set; }

        [Column("heure_entree")]
        public DateTime HeureEntree { get; set; }

        [Column("heure_sortie")]
        public DateTime? HeureSortie { get; set; }

        [Column("montant_facture")]
        public decimal? MontantFacture { get; set; }

        [Column("est_terminee")]
        public bool EstTerminee { get; set; } = false;

        // Navigation properties
        public Vehicule Vehicule { get; set; } = null!;
        public ICollection<AuditModification> AuditModifications { get; set; } = new List<AuditModification>();
    }
}
