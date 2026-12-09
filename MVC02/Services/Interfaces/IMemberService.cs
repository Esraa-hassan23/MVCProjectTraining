using Microsoft.AspNetCore.Mvc;
using MVC02.ViewModels.Member;

namespace MVC02.Services.Interfaces
{
    public interface IMemberService 
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default!);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default!);
        Task<bool> CreateMemberASync(CreateMemberViewModel model, CancellationToken ct = default!);
        Task<EditMemberViewModel?> GetMemberToUpdateAsync([FromRoute] int id, CancellationToken ct = default!);

        Task<bool> UpdateMemberAsync([FromRoute] int id, EditMemberViewModel viewModel, CancellationToken ct = default!);

        Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default!);

        Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default!);
    }
}
