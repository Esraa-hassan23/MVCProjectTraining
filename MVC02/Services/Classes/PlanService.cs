using MVC02.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Plan;

namespace MVC02.Services.Classes
{
    public class PlanService :IPlanService
    {
        private readonly IPlanRepository _PlanRepo;
        private readonly IMemberShipRepository _MembershipRepo;

        public PlanService (IPlanRepository planRepo , IMemberShipRepository MembershipRepo)
        {
            _PlanRepo = planRepo;
            _MembershipRepo = MembershipRepo;
        }


        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct)
        {
            var plans = await _PlanRepo.GetAllPlansAsync(ct);
            var planViewModel = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            });

            return planViewModel;
        }

        public async Task<UpdatedPlanViewModel?> FindPlanViewModelByIdAsync(int id, CancellationToken ct)
        {
            var plan = await _PlanRepo.FindPlanByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
                return null;

            if (await HasCurrentMembership(id,ct))
                return null;


            return new UpdatedPlanViewModel()
            {

                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                PlanName = plan.Name
            };
        }


        public async Task<bool> UpdatePlanViewModelAsync(int id, UpdatedPlanViewModel updatedPlan, CancellationToken ct)
        {

            var plan = await _PlanRepo.FindPlanByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
            {
                return false;
            }
         
            if (await HasCurrentMembership(id,ct))
            {
                return false;
            }

            plan.Price = updatedPlan.Price;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.Description = updatedPlan.Description;
            plan.UpdatedAt = DateTime.Now;

            return await _PlanRepo.UpdatedPlanAsync(ct) > 0;
            
        
    }

        private async Task<bool> HasCurrentMembership(int id ,CancellationToken ct)
        {
            return await _MembershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct );
        }

        public async Task<bool> ToggelPlanStatus(int id, CancellationToken ct = default)
        {
            var plan =await _PlanRepo.FindPlanByIdAsync(id, ct);

            if(plan is null || plan.IsActive && await HasCurrentMembership(id, ct))
            {
                return false;
            }
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

          return  await _PlanRepo.UpdatedPlanAsync(ct)>0;
            
        }
    }
}
