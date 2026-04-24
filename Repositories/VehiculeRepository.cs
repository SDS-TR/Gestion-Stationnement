using Microsoft.EntityFrameworkCore;
using GestionStationnement.Data;
using GestionStationnement.Models;

namespace GestionStationnement.Repositories
{
    public class VehiculeRepository : IVehiculeRepository
    {
        private readonly ApplicationDbContext _context;

        public VehiculeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Vehicule>> GetAllAsync()
        {
            return await _context.Vehicules
                .AsNoTracking()
                .OrderBy(v => v.Marque)
                .ToListAsync();
        }

        public async Task<Vehicule?> GetByIdAsync(int id)
        {
            return await _context.Vehicules
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.VehiculeId == id);
        }

        public async Task<Vehicule> CreateAsync(Vehicule vehicule)
        {
            _context.Vehicules.Add(vehicule);
            await _context.SaveChangesAsync();
            return vehicule;
        }

        public async Task<Vehicule?> UpdateAsync(int id, Vehicule vehicule)
        {
            var existingVehicule = await _context.Vehicules.FindAsync(id);
            if (existingVehicule == null) return null;

            existingVehicule.Marque = vehicule.Marque;
            existingVehicule.Modele = vehicule.Modele;
            existingVehicule.Couleur = vehicule.Couleur;
            existingVehicule.Description = vehicule.Description;

            await _context.SaveChangesAsync();
            return existingVehicule;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Vehicules.AnyAsync(v => v.VehiculeId == id);
        }
    }
}
