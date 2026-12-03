using System.Linq.Expressions;
using MVC02.Entities;
using MVC02.Interfaces;

namespace MVC02.Services.Classes
{
    public class MembershipService : IMemberShipRepository
    {
        private readonly IMemberShipRepository _MembershipRepo;

      public  MembershipService(IMemberShipRepository membershipRepo)
        {
            _MembershipRepo = membershipRepo;
        }

        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct)
        {
            var isFoundMembership = await _MembershipRepo.AnyAsync(predicate, ct);

            return isFoundMembership;
        }
    }
}
