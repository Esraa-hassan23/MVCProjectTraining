using AutoMapper;
using AutoMapper.Execution;
using Microsoft.AspNetCore.Mvc;
using MVC02.Context;
using MVC02.Entities;
using MVC02.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Member;
using MVC02.ViewModels.Trainer;

namespace MVC02.Services.Classes
{
    public class TrainerService : ITrainerService

    { private readonly ITrainerRepository _trainerRepo;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository ,IMapper mapper) {
            _trainerRepo = trainerRepository;
            _mapper = mapper;
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var isPhoneNotUnique = await _trainerRepo.AnyAsync(t => t.Phone == model.Phone && t.Id != model.Id);
            var isEmailNotUnique = await _trainerRepo.AnyAsync(t => t.Email == model.Email && t.Id != model.Id);

            if (isPhoneNotUnique || isEmailNotUnique) return false;

           var trainer = _mapper.Map<CreateTrainerViewModel, Trainer>(model);

            return await _trainerRepo.AddAsync(trainer) > 0;

        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var Trainers = await _trainerRepo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<Trainer>, IEnumerable<TrainerViewModel>>(Trainers);

        }

       public async Task<TrainerDetailsViewModel?> GetTrainerDetailsByIdAsync([FromRoute] int id, CancellationToken ct = default!)
        {
            var trainer = await _trainerRepo.FirstOrDefaultAsync(t => t.Id == id, ct: ct);

            if (trainer is null) return null;

            return _mapper.Map<Trainer, TrainerDetailsViewModel>(trainer);

        }

        public async Task<EditTainerViewModel?> GetTrainerToEditByIdAsync([FromRoute] int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.FirstOrDefaultAsync(t => t.Id == id);
            if (trainer is null) return null;

          return _mapper.Map<Trainer, EditTainerViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, EditTainerViewModel viewModel, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.FirstOrDefaultAsync(t => t.Id == id,true,ct);
            if (trainer is null) return false;

            var isPhoneNotUnique = await _trainerRepo.AnyAsync(t => t.Phone == viewModel.Phone && t.Id != viewModel.Id);
            var isEmailNotUnique = await _trainerRepo.AnyAsync(t => t.Email == viewModel.Email && t.Id != viewModel.Id);

            if (isPhoneNotUnique || isEmailNotUnique) return false;

           var model = _mapper.Map<EditTainerViewModel, Trainer>(viewModel,trainer);

           var result =  await _trainerRepo.UpdateAsync(ct) > 0;

            return result;

            


        }
    }
}
