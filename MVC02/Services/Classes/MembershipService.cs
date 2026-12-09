using System.Linq.Expressions;
using AutoMapper;
using MVC02.Entities;
using MVC02.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Membership;

namespace MVC02.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMemberShipRepository _MembershipRepo;
        private readonly IMapper _mapper;
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;

        public  MembershipService(IMemberShipRepository membershipRepo ,IMapper mapper,
            IMemberRepository memberRepository , IPlanRepository planRepository)
        {
            _MembershipRepo = membershipRepo;
            _mapper = mapper;
            _memberRepository = memberRepository;
            _planRepository = planRepository;
        }

        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct)
        {
            var isFoundMembership = await _MembershipRepo.AnyAsync(predicate, ct);

            return isFoundMembership;
        }

        public async Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var membership =await _MembershipRepo.FirstOrDefaultAsync(m => m.MemberId == memberId && m.EndDate > now ,true,ct);

            if (membership is null) return false;

            int affected;

            if(membership.StartDate > now)
            {
                affected = await _MembershipRepo.DeleteAsync(membership, ct) ;
            }else
            {
                membership.EndDate = now;
                membership.UpdatedAt = now;

                affected = await _memberRepository.UpdateAsync(ct) ;
            }

            return affected > 0;


        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            //memberId 
            if (!await _memberRepository.AnyAsync(m => m.Id == model.MemberId)) return false;

            //planId
            var plan = await _planRepository.FindPlanByIdAsync(model.PlanId , ct);
            if (plan is null || !plan.IsActive) return false;

            var now = DateTime.Now;
            var startDate = model.StartDate ?? now;

            //startDate 

            if(startDate.Date < now.Date) return false;

            var latestEndDate = await _MembershipRepo.GetLatestEndDateAsync(model.MemberId, now, ct);

            if (latestEndDate.HasValue && latestEndDate.Value > model.StartDate  )
            {
                model.StartDate = latestEndDate.Value;
            }

            var entity = new MemberShip()
            {
                PlanId = plan.Id,
                MemberId = model.MemberId,
                CreatedAt = now,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)

            };

            return await _MembershipRepo.AddAsync(entity,ct) > 0;
            
           
            


        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var model =   /*await _MembershipRepo.GetAllMembershipWithMemberAndPlanAsync(m => m.EndDate > DateTime.Now ,ct)*/
                   await _MembershipRepo.GetAllMembershipWithMemberAndPlanAsync(ct:ct);

           return _mapper.Map<IEnumerable<MemberShip>, IEnumerable<MembershipViewModel>>(model);

        }

        public async Task<IEnumerable<MemberSelectListViewModel>> LoadMemberSelectListAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> LoadPlanSelectListAsync(CancellationToken ct = default)
        {
            var plans =await _planRepository.GetAllPlansAsync(ct);
           plans = plans.Where(p => p.IsActive);

            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);

        }
    }
}
