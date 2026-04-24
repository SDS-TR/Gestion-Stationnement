using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionStationnement.Models
{
    public class Vehicule
    {
        [Key]
        public int VehiculeId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("marque")]
        public string Marque { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Column("modele")]
        public string Modele { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        [Column("couleur")]
        public string Couleur { get; set; } = string.Empty;

        [StringLength(200)]
        [Column("description")]
        public string? Description { get; set; }

        // Navigation property for sessions
        public ICollection<SessionStationnement> Sessions { get; set; } = new List<SessionStationnement>();
    }
}
