using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionStationnement.Models
{
    public class AuditModification
    {
        [Key]
        public int AuditId { get; set; }

        [Required]
        [Column("session_id")]
        public int SessionId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("champ_modifie")]
        public string ChampModifie { get; set; } = string.Empty;

        [StringLength(500)]
        [Column("ancienne_valeur")]
        public string? AncienneValeur { get; set; }

        [StringLength(500)]
        [Column("nouvelle_valeur")]
        public string? NouvelleValeur { get; set; }

        [Column("date_modification")]
        public DateTime DateModification { get; set; }

        [Required]
        [StringLength(100)]
        [Column("modifie_par")]
        public string ModifiePar { get; set; } = string.Empty;

        // Navigation property
        [ForeignKey("SessionId")]
        public SessionStationnement Session { get; set; } = null!;
    }
}
