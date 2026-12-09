using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MVC02.Context;
using MVC02.Entities;
using MVC02.Interfaces;

namespace MVC02.Repository
{
    public class MemberShipRepository : GenericRepository<MemberShip> , IMemberShipRepository
    {
        private readonly GymDbContext _DbContext;
       public MemberShipRepository(GymDbContext dbContext):base(dbContext)
        {
            _DbContext = dbContext;
        }

        public async Task<IEnumerable<MemberShip>> GetAllMembershipWithMemberAndPlanAsync
            (Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<MemberShip> query = _DbContext.MemberShips.AsNoTracking().
                                               Include(m => m.Plan).
                                               Include(m => m.Member);

            if(predicate is not null)
            {
                query.Where(predicate);
            }

            return await query.OrderBy(m => m.StartDate).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            var query = await _DbContext.MemberShips.
                Where(m => m.MemberId == memberId && m.EndDate > now).
                MaxAsync(m => (DateTime?)m.EndDate ,ct);

            return query;
        }
    }
}
