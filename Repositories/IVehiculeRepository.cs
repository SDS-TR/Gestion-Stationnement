using GestionStationnement.Models;

namespace GestionStationnement.Repositories
{
    public interface IVehiculeRepository
    {
        Task<IEnumerable<Vehicule>> GetAllAsync();
        Task<Vehicule?> GetByIdAsync(int id);
        Task<Vehicule> CreateAsync(Vehicule vehicule);
        Task<Vehicule?> UpdateAsync(int id, Vehicule vehicule);
        Task<bool> ExistsAsync(int id);
    }
}
