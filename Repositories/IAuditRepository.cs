using GestionStationnement.Models;

namespace GestionStationnement.Repositories
{
    public interface IAuditRepository
    {
        Task<IEnumerable<AuditModification>> GetBySessionIdAsync(int sessionId);
        Task<AuditModification> CreateAsync(AuditModification audit);
    }
}
