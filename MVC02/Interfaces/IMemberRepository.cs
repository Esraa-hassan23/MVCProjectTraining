using System.Linq.Expressions;
using MVC02.Entities;
using MVC02.ViewModels;

namespace MVC02.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default!);
        Task<Member?> GetMemberByIdWithMembershipStatusAsync(int id, CancellationToken ct = default!);

        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default!);
        Task<int> AddMemberAsync(Member entity, CancellationToken ct = default!);

    }
}
