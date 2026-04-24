using System.ComponentModel.DataAnnotations;

namespace GestionStationnement.DTOs
{
    public class SessionDto
    {
        public int SessionId { get; set; }
        public int VehiculeId { get; set; }
        public DateTime HeureEntree { get; set; }
        public DateTime? HeureSortie { get; set; }
        public decimal? MontantFacture { get; set; }
        public bool EstTerminee { get; set; }
        public VehiculeDto? Vehicule { get; set; }
    }

    public class CreateSessionDto
    {
        [Required(ErrorMessage = "L'ID du véhicule est obligatoire")]
        public int VehiculeId { get; set; }
    }

    public class SortieSessionDto
    {
        public DateTime? HeureSortie { get; set; }
    }

    public class ModifierSessionDto
    {
        [Required(ErrorMessage = "L'heure de sortie est obligatoire")]
        public DateTime HeureSortie { get; set; }
        
        [Required(ErrorMessage = "L'identifiant de l'employé est obligatoire")]
        public string ModifiePar { get; set; } = string.Empty;
    }

    public class SessionPeriodeDto
    {
        [Required(ErrorMessage = "La date de début est obligatoire")]
        public DateTime DateDebut { get; set; }

        [Required(ErrorMessage = "La date de fin est obligatoire")]
        public DateTime DateFin { get; set; }
    }
}
