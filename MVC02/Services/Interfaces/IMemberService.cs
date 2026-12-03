using MVC02.ViewModels;

namespace MVC02.Services.Interfaces
{
    public interface IMemberService 
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default!);
        Task<MemberDetailsViewModel?> GetMemberByIdAsync(int id, CancellationToken ct = default!);
        Task<bool> CreateMemberASync(CreateMemberViewModel model, CancellationToken ct = default!);

    }
}
