using System.Linq.Expressions;
using MVC02.Entities;
using MVC02.ViewModels.Membership;

namespace MVC02.Interfaces
{
    public interface IMemberShipRepository : IGenericRepository<MemberShip>
    {
        Task<IEnumerable<MemberShip>> GetAllMembershipWithMemberAndPlanAsync
           (Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default!);


        Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default!);

    }
}
