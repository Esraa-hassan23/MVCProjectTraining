using System.Linq.Expressions;
using MVC02.Entities;
using MVC02.ViewModels;

namespace MVC02.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<Member?> GetMemberByIdWithMembershipStatusAsync(int id, CancellationToken ct = default!);

        Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default!);

       



    }
}
