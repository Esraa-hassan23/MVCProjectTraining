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
    }
}
