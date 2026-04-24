namespace GestionStationnement.Services
{
    public class PricingService : IPricingService
    {
        public decimal CalculateAmount(DateTime heureEntree, DateTime heureSortie, decimal tarif15Min, decimal tarifHeure, decimal tarifJour)
        {
            var duration = heureSortie - heureEntree;
            
            // Si la durée dépasse 24 heures, appliquer le tarif journalier
            if (duration.TotalHours >= 24)
            {
                var jours = Math.Floor(duration.TotalHours / 24);
                var heuresRestantes = duration.TotalHours % 24;
                
                var montantTotal = (decimal)jours * tarifJour;
                
                // Calculer le montant pour les heures restantes
                if (heuresRestantes > 0)
                {
                    montantTotal += CalculatePartialDay(heuresRestantes, tarif15Min, tarifHeure);
                }
                
                return Math.Min(montantTotal, tarifJour); // Cap au tarif journalier
            }
            
            // Pour les durées inférieures à 24 heures
            return CalculatePartialDay(duration.TotalHours, tarif15Min, tarifHeure);
        }
        
        private decimal CalculatePartialDay(double totalHours, decimal tarif15Min, decimal tarifHeure)
        {
            var heuresCompletes = (decimal)Math.Floor(totalHours);
            var minutesRestants = (totalHours - Math.Floor(totalHours)) * 60;
            
            decimal montant = 0;
            
            // Calculer les heures complètes
            if (heuresCompletes > 0)
            {
                // Comparer le coût des heures complètes vs les incréments de 15 minutes
                var coutHeuresCompletes = heuresCompletes * tarifHeure;
                var coutIncrements = heuresCompletes * 4 * tarif15Min;
                
                montant += Math.Min(coutHeuresCompletes, coutIncrements);
            }
            
            // Calculer les minutes restantes
            if (minutesRestants > 0)
            {
                var increments15Min = Math.Ceiling(minutesRestants / 15);
                montant += (decimal)increments15Min * tarif15Min;
            }
            
            return montant;
        }
    }
}
