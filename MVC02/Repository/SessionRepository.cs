using Microsoft.EntityFrameworkCore;
using MVC02.Context;
using MVC02.Entities;
using MVC02.Interfaces;
using MVC02.Services.Interfaces;

namespace MVC02.Repository
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<IEnumerable<Session>> GetAllSessionWithTrainerAsync(CancellationToken ct = default)
        {
           return await _dbContext.Sessions.AsNoTracking().Include(s => s.Trainer).ToListAsync();
        }

        public async Task<Session?> GetSessionByIdWithTrainerAsync(int id, CancellationToken ct = default)
        {
            var session = await _dbContext.Sessions.AsNoTracking().Include(s => s.Trainer).FirstOrDefaultAsync(s => s.Id == id);

            return session is null ? null : session;
        }
    }
}
