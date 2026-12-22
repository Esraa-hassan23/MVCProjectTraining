using MVC02.Entities;
using MVC02.Interfaces;
using MVC02.ViewModels.Session;

namespace MVC02.Services.Interfaces
{
    public interface ISessionService 
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default!);

        Task<SessionDetailsViewModel?> GetSessionDetailsById(int id, CancellationToken ct = default!);

        Task<UpdateSessionViewModel?> GetSessionDetailsByIdToEditAsync(int id, CancellationToken ct = default!);

        Task<bool> UpdateSessionASync(int id, UpdateSessionViewModel model, CancellationToken ct = default!);

        Task<IEnumerable<TrainerSelectLIstViewModel>> GetAllTrainerAsync(CancellationToken ct = default!);

        Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default!);

        Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default!);
    }
}
