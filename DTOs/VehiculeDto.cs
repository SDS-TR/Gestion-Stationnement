using System.ComponentModel.DataAnnotations;

namespace GestionStationnement.DTOs
{
    public class VehiculeDto
    {
        public int VehiculeId { get; set; }

        [Required(ErrorMessage = "La marque est obligatoire")]
        [StringLength(50, ErrorMessage = "La marque ne peut pas dépasser 50 caractères")]
        public string Marque { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le modèle est obligatoire")]
        [StringLength(50, ErrorMessage = "Le modèle ne peut pas dépasser 50 caractères")]
        public string Modele { get; set; } = string.Empty;

        [Required(ErrorMessage = "La couleur est obligatoire")]
        [StringLength(30, ErrorMessage = "La couleur ne peut pas dépasser 30 caractères")]
        public string Couleur { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "La description ne peut pas dépasser 200 caractères")]
        public string? Description { get; set; }
    }

    public class CreateVehiculeDto
    {
        [Required(ErrorMessage = "La marque est obligatoire")]
        [StringLength(50, ErrorMessage = "La marque ne peut pas dépasser 50 caractères")]
        public string Marque { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le modèle est obligatoire")]
        [StringLength(50, ErrorMessage = "Le modèle ne peut pas dépasser 50 caractères")]
        public string Modele { get; set; } = string.Empty;

        [Required(ErrorMessage = "La couleur est obligatoire")]
        [StringLength(30, ErrorMessage = "La couleur ne peut pas dépasser 30 caractères")]
        public string Couleur { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "La description ne peut pas dépasser 200 caractères")]
        public string? Description { get; set; }
    }
}
