using Microsoft.EntityFrameworkCore;
using GestionStationnement.Data;
using GestionStationnement.Models;

namespace GestionStationnement.Repositories
{
    public class AuditRepository : IAuditRepository
    {
        private readonly ApplicationDbContext _context;

        public AuditRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AuditModification>> GetBySessionIdAsync(int sessionId)
        {
            return await _context.AuditModifications
                .Where(a => a.SessionId == sessionId)
                .OrderByDescending(a => a.DateModification)
                .ToListAsync();
        }

        public async Task<AuditModification> CreateAsync(AuditModification audit)
        {
            audit.DateModification = DateTime.UtcNow;
            _context.AuditModifications.Add(audit);
            await _context.SaveChangesAsync();
            return audit;
        }
    }
}
