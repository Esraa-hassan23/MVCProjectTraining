using MVC02.Entities;

namespace MVC02.Interfaces
{
    public interface ISessionRepository :IGenericRepository<Session>
    {
        Task<IEnumerable<Session>> GetAllSessionWithTrainerAsync(CancellationToken ct = default!);
        Task<Session?> GetSessionByIdWithTrainerAsync(int id, CancellationToken ct = default!);
    }
}
