using MVC02.ViewModels.Analytic;

namespace MVC02.Services.Interfaces
{
    public interface IAnalyticService 
    {
        Task<AnalyticViewModel> GetAnalyticDataAsync(CancellationToken ct = default!);
    }
}
