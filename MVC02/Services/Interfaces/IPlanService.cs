using MVC02.ViewModels.Plan;

namespace MVC02.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default!);

        Task<UpdatedPlanViewModel?> FindPlanViewModelByIdAsync(int id, CancellationToken ct= default!);

        Task<bool> UpdatePlanViewModelAsync(int id, UpdatedPlanViewModel updatedPlan, CancellationToken ct = default!);

        Task<bool> ToggelPlanStatus(int id, CancellationToken ct = default!);
    }
}
