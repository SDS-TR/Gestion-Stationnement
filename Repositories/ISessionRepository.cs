using GestionStationnement.Models;

namespace GestionStationnement.Repositories
{
    public interface ISessionRepository
    {
        Task<IEnumerable<SessionStationnement>> GetAllAsync();
        Task<IEnumerable<SessionStationnement>> GetActiveSessionsAsync();
        Task<IEnumerable<SessionStationnement>> GetSessionsByPeriodAsync(DateTime dateDebut, DateTime dateFin);
        Task<SessionStationnement?> GetByIdAsync(int id);
        Task<SessionStationnement> CreateAsync(SessionStationnement session);
        Task<SessionStationnement?> UpdateAsync(int id, SessionStationnement session);
        Task<bool> ExistsAsync(int id);
        Task<int> GetActiveCountAsync();
        Task<decimal> GetTodayRevenueAsync();
    }
}
