using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MVC02.Entities;
using MVC02.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Member;

namespace MVC02.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _MemberRepo;
        private readonly IMapper _Mapper;
        private readonly IMemberShipRepository _MembershipRepo;
        private readonly IAttachmentService _attachmentService;
        private const string PhotoFolderName = "MemberPictures";


        public MemberService(IMemberRepository MemberRepo, IMapper mapper ,
            IMemberShipRepository MembershipRepo,IAttachmentService attachmentService)
        {
            _MemberRepo = MemberRepo;
            _Mapper = mapper;
            _MembershipRepo = MembershipRepo;
           _attachmentService = attachmentService;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default!)
        {
            var members = await _MemberRepo.GetAllAsync(ct);

            var memberViewModel = _Mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);

            return memberViewModel;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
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


            if (await _MemberRepo.AnyAsync(m => m.Phone == model.Phone )) return false;

            if (await _MemberRepo.AnyAsync(m => m.Email == model.Email)) return false;


            await using var photoStream = model.PhotoFile.OpenReadStream();

            var photo =await _attachmentService.UploadAsync(photoStream, PhotoFolderName, model.PhotoFile.FileName,ct);

            if (string.IsNullOrEmpty(photo)) return false;

            var member = _Mapper.Map<Member>(model);
            member.Photo = photo;


            var result =  await _MemberRepo.AddAsync(member, ct) > 0;

            if (!result)
            {
                _attachmentService.Delete(PhotoFolderName, photo);
                return result;
            }

            return result;


        }

        public async Task<EditMemberViewModel?> GetMemberToUpdateAsync([FromRoute] int id, CancellationToken ct = default)
        {
            var model = await _MemberRepo.FirstOrDefaultAsync(m => m.Id == id,false,ct);
           
                return model is null ? null : _Mapper.Map<EditMemberViewModel>(model);
           

        }

        public async Task<bool> UpdateMemberAsync(int id, EditMemberViewModel viewModel, CancellationToken ct = default)
        {
            var member = await _MemberRepo.FirstOrDefaultAsync(m =>  m.Id == viewModel.Id, true,ct);
            if (member is null) {
                return false;
            }

        
            if (await _MemberRepo.AnyAsync(m=>m.Email==viewModel.Email && m.Id !=viewModel.Id )) return false;
            if (await _MemberRepo.AnyAsync(m=> m.Phone == viewModel.Phone && m.Id != viewModel.Id)) return false;


            var model =  _Mapper.Map<EditMemberViewModel,Member>(viewModel,member);
          return await _MemberRepo.UpdateAsync(ct) > 0;


        }

        public async Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default)
        {
            var member =await _MemberRepo.FirstOrDefaultAsync(m => m.Id == id,true,ct);

            if (member is null) return false;

            var hasActiveMembership =await _MembershipRepo.AnyAsync(m => m.MemberId == member.Id && m.EndDate > DateTime.Now ,ct);
            if (hasActiveMembership) return false;

         var result =   await _MemberRepo.DeleteAsync(member, ct) > 0 ;

            if(result && member.Photo is not null)
            {
                _attachmentService.Delete(PhotoFolderName, member.Photo);
            }
            return result;

        }

        public async Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await _MemberRepo.GetMemberPhotoAsync(memberId, ct);
        }
    }
}
