using MVC02.Entities;
using MVC02.Interfaces;
using MVC02.ViewModels.Session;

namespace MVC02.Services.Interfaces
{
    public interface ISessionService 
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default!);
    }
}
