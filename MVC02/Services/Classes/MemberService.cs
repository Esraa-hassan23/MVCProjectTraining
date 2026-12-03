using AutoMapper;
using MVC02.Entities;
using MVC02.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels;

namespace MVC02.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _MemberRepo;
        private readonly IMapper _Mapper;

        public MemberService(IMemberRepository MemberRepo, IMapper mapper)
        {
            _MemberRepo = MemberRepo;
            _Mapper = mapper;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default!)
        {
            var members = await _MemberRepo.GetAllMembersAsync(ct);

            var memberViewModel = _Mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);

            return memberViewModel;
        }

        public async Task<MemberDetailsViewModel?> GetMemberByIdAsync(int id, CancellationToken ct = default)
        {
            var member = await _MemberRepo.GetMemberByIdWithMembershipStatusAsync(id, ct);
            if (member is null)
                return null;

            var membership = member.MemberSubscriptions.FirstOrDefault();

            var viewModel = _Mapper.Map<MemberDetailsViewModel>(member);

            viewModel.MembershipStatus = membership is null ? null :
             membership.StartDate > DateTime.Now ? "Upcoming" : "Active";

            return viewModel;
        }

        public async Task<bool> CreateMemberASync(CreateMemberViewModel model, CancellationToken ct = default!)
        {
           if(DateTime.TryParse(model.DOB, out DateTime DOB))
            {
                if (DOB.Date > DateTime.Today.AddYears(-16)) return false;

            }


            if (await _MemberRepo.AnyAsync(m => m.Phone == model.Phone && m.Id != model.Id)) return false;

            if (await _MemberRepo.AnyAsync(m => m.Email == model.Email && m.Id != model.Id)) return false;

            var member = _Mapper.Map<Member>(model); //handel mapper

            return await _MemberRepo.AddMemberAsync(member, ct) > 0;


        }
    }
}
