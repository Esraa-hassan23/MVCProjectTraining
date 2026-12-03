using System.Linq.Expressions;
using MVC02.Entities;

namespace MVC02.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct);
    }
}
