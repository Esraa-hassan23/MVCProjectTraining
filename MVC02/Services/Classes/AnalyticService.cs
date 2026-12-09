using MVC02.Entities;
using MVC02.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Analytic;

namespace MVC02.Services.Classes
{
    public class AnalyticService : IAnalyticService
    {
        private readonly IGenericRepository<Member> _MemberRepo;
        private readonly IGenericRepository<Trainer> _TrainerRepo;
        private readonly IGenericRepository<Session> _SessionRepo;
        private readonly IPlanRepository _PlanRepo;


        public AnalyticService(IGenericRepository<Member> MemberRepo,
            IGenericRepository<Trainer> TrainerRepo,
            IGenericRepository<Session> SessionRepo,
            IPlanRepository PlanRepo)
        {
            _MemberRepo = MemberRepo;
            _PlanRepo = PlanRepo;
            _SessionRepo = SessionRepo;
            _TrainerRepo = TrainerRepo;
        
        }
        public async Task<AnalyticViewModel> GetAnalyticDataAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;

            var plans =await _PlanRepo.GetAllPlansAsync(ct);
            var activePlans = plans.Where(p => p.IsActive);

            return new AnalyticViewModel()
            {
                TotalMembers = await _MemberRepo.CountAsync(ct: ct),
                ActiveMembers = await _MemberRepo.CountAsync(m => m.MemberSubscriptions.
                Any(m => m.StartDate <= now && m.EndDate > now), ct),
                TotalTrainers = await _TrainerRepo.CountAsync(ct: ct),
                ActivePlans = activePlans.Count(),
                UpcomingSessions = await _SessionRepo.CountAsync(s => s.StartDate > now, ct),
                OngoingSessions = await _SessionRepo.CountAsync(s => s.StartDate <= now && s.EndDate > now, ct),
                CompletedSessions = await _SessionRepo.CountAsync(s => s.EndDate < now, ct)

            };

        }
    }
}
