using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MVC02.Context;
using MVC02.Entities;
using MVC02.Interfaces;
using MVC02.ViewModels;

namespace MVC02.Repository
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext _DbContext;

        public MemberRepository(GymDbContext DbContext) : base(DbContext)
        {
            _DbContext = DbContext;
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

        public async Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default)=>
                  await _DbContext.Members.Where(m => m.Id == memberId).Select(m => m.Photo).FirstOrDefaultAsync();
       
    }
}
