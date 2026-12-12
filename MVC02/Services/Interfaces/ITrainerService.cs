using Microsoft.AspNetCore.Mvc;
using MVC02.ViewModels.Trainer;

namespace MVC02.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default!);

        Task<TrainerDetailsViewModel?> GetTrainerDetailsByIdAsync([FromRoute] int id, CancellationToken ct = default!);

        Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default!);

        Task<EditTainerViewModel?> GetTrainerToEditByIdAsync([FromRoute] int id, CancellationToken ct = default!);

        Task<bool> UpdateTrainerAsync(int id, EditTainerViewModel model, CancellationToken ct = default!);

        Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default!);
    }
}
