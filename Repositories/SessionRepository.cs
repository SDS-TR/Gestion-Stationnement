using Microsoft.EntityFrameworkCore;
using GestionStationnement.Data;
using GestionStationnement.Models;

namespace GestionStationnement.Repositories
{
    public class SessionRepository : ISessionRepository
    {
        private readonly ApplicationDbContext _context;

        public SessionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SessionStationnement>> GetAllAsync()
        {
            return await _context.SessionStationnements
                .AsNoTracking()
                .Include(s => s.Vehicule)
                .OrderByDescending(s => s.HeureEntree)
                .ToListAsync();
        }

        public async Task<IEnumerable<SessionStationnement>> GetActiveSessionsAsync()
        {
            return await _context.SessionStationnements
                .AsNoTracking()
                .Include(s => s.Vehicule)
                .Where(s => !s.EstTerminee)
                .OrderByDescending(s => s.HeureEntree)
                .ToListAsync();
        }

        public async Task<IEnumerable<SessionStationnement>> GetSessionsByPeriodAsync(DateTime dateDebut, DateTime dateFin)
        {
            var datefinInclusive = dateFin.AddDays(1);
            return await _context.SessionStationnements
                .AsNoTracking()
                .Include(s => s.Vehicule)
                .Where(s => s.EstTerminee &&
                            s.HeureEntree >= dateDebut &&
                            s.HeureEntree < datefinInclusive)
                .OrderByDescending(s => s.HeureEntree)
                .ToListAsync();
        }

        public async Task<SessionStationnement?> GetByIdAsync(int id)
        {
            return await _context.SessionStationnements
                .Include(s => s.Vehicule)
                .FirstOrDefaultAsync(s => s.SessionId == id);
        }

        public async Task<SessionStationnement> CreateAsync(SessionStationnement session)
        {
            session.HeureEntree = DateTime.UtcNow;
            _context.SessionStationnements.Add(session);
            await _context.SaveChangesAsync();
            return session;
        }

        public async Task<SessionStationnement?> UpdateAsync(int id, SessionStationnement session)
        {
            var existingSession = await _context.SessionStationnements
                .Include(s => s.Vehicule)
                .FirstOrDefaultAsync(s => s.SessionId == id);

            if (existingSession == null) return null;

            existingSession.HeureSortie = session.HeureSortie;
            existingSession.MontantFacture = session.MontantFacture;
            existingSession.EstTerminee = session.EstTerminee;

            await _context.SaveChangesAsync();
            return existingSession;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.SessionStationnements.AnyAsync(s => s.SessionId == id);
        }

        public async Task<int> GetActiveCountAsync()
        {
            return await _context.SessionStationnements.CountAsync(s => !s.EstTerminee);
        }

        public async Task<decimal> GetTodayRevenueAsync()
        {
            var today = DateTime.UtcNow.Date;
            return await _context.SessionStationnements
                .AsNoTracking()
                .Where(s => s.EstTerminee && s.HeureSortie.HasValue && s.HeureSortie.Value.Date == today)
                .SumAsync(s => s.MontantFacture ?? 0);
        }
    }
}
