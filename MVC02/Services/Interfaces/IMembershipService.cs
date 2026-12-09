using System.Linq.Expressions;
using MVC02.Entities;
using MVC02.ViewModels.Membership;

namespace MVC02.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct);

        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default!);

        Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default!);

        Task<IEnumerable<PlanSelectListViewModel>> LoadPlanSelectListAsync(CancellationToken ct = default!);
        Task<IEnumerable<MemberSelectListViewModel>> LoadMemberSelectListAsync(CancellationToken ct = default!);

        Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default!);

    }
}
