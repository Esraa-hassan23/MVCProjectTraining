using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MVC02.Context;
using MVC02.Entities;
using MVC02.Interfaces;
using MVC02.ViewModels;

namespace MVC02.Repository
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _DbContext;

        public MemberRepository (GymDbContext DbContext)
        {
            _DbContext = DbContext;
        }
        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
            return await _DbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetMemberByIdWithMembershipStatusAsync(int id, CancellationToken ct = default)
        {
            return await _DbContext.Members.AsNoTracking().
                   Include(m => m.MemberSubscriptions.
                   Where(ms => ms.EndDate > DateTime.Now).
                   OrderBy(ms => ms.StartDate).
                   Take(1)).
                   ThenInclude(ms => ms.Plan).FirstOrDefaultAsync(m => m.Id == id, ct);

        }

       public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default!)
        {
            return await _DbContext.Members.AnyAsync(predicate, ct);
        }

       public async Task<int> AddMemberAsync(Member entity, CancellationToken ct = default!)
        {
          await  _DbContext.AddAsync(entity);
           return await _DbContext.SaveChangesAsync();
        }
    }
}
