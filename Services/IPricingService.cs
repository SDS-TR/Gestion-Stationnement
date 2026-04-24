namespace GestionStationnement.Services
{
    public interface IPricingService
    {
        decimal CalculateAmount(DateTime heureEntree, DateTime heureSortie, decimal tarif15Min, decimal tarifHeure, decimal tarifJour);
    }
}
