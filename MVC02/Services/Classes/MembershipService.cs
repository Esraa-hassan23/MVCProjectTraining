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

        public  MembershipService(IMemberShipRepository membershipRepo ,IMapper mapper)
        {
            _MembershipRepo = membershipRepo;
            _mapper = mapper;
        }

        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct)
        {
            var isFoundMembership = await _MembershipRepo.AnyAsync(predicate, ct);

            return isFoundMembership;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var model =   /*await _MembershipRepo.GetAllMembershipWithMemberAndPlanAsync(m => m.EndDate > DateTime.Now ,ct)*/
                   await _MembershipRepo.GetAllMembershipWithMemberAndPlanAsync(ct:ct);

           return _mapper.Map<IEnumerable<MemberShip>, IEnumerable<MembershipViewModel>>(model);

        }

      
    }
}
