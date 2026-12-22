using AutoMapper;
using MVC02.Entities;
using MVC02.Interfaces;
using MVC02.Repository;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Session;
using static System.Collections.Specialized.BitVector32;

namespace MVC02.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly IMapper _mapper;
        private readonly ITrainerRepository _trainerRepository;

        public SessionService( ISessionRepository sessionRepository,IMapper mapper,ITrainerRepository trainerRepository)
        {
            _sessionRepository = sessionRepository;
            _mapper = mapper;
            _trainerRepository = trainerRepository;
        }

       

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions =await _sessionRepository.GetAllSessionWithTrainerAsync(ct);

            var viewModel = _mapper.Map<IEnumerable<Session>, IEnumerable<SessionViewModel>>(sessions);

            
            return viewModel;
        }

        public async Task<IEnumerable<TrainerSelectLIstViewModel>> GetAllTrainerAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);

            return trainers.Select(t => new TrainerSelectLIstViewModel()
            {
                Id = t.Id,
                Name = t.Name
            });

        }

        public async Task<SessionDetailsViewModel?> GetSessionDetailsById(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetSessionByIdWithTrainerAsync(id, ct);

            if (session is null) return null;

            return _mapper.Map<SessionDetailsViewModel>(session);
        }

        public async Task<UpdateSessionViewModel?> GetSessionDetailsByIdToEditAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetSessionByIdWithTrainerAsync(id, ct);

            if (session is null) return null;

            return _mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<bool> UpdateSessionASync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdAsync(id, ct);
            if (session is null) return false;

            var now = DateTime.Now;

            //not upcoming
            if (!(session.StartDate > now)) return false;

            // trainer in another session 

            if (await _sessionRepository.AnyAsync(s =>
            s.TrainerId == session.TrainerId && 
            s.StartDate == session.StartDate&&
            s.Id != session.Id))
                return false;

            if (session.StartDate > session.EndDate) return false;

            _mapper.Map(model, session);
            session.UpdatedAt = now;
            var result = await _sessionRepository.UpdateAsync(ct) > 0;
            return result;
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            var now = DateTime.Now;

            //not upcoming
            if (!(model.StartDate > now)) return false;

            // trainer in another session 

            if (await _sessionRepository.AnyAsync(s =>
            s.TrainerId == model.TrainerId &&
            s.StartDate == model.StartDate
            ))
                return false;

            if (model.StartDate > model.EndDate) return false;

            var session = _mapper.Map<Session>(model);
            var result = await _sessionRepository.AddAsync(session, ct) > 0;
            return result;


        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdAsync(id,ct);

            if (session is null) return false;
            var now = DateTime.Now;

            if (session.StartDate == now) return false;

            var result = await _sessionRepository.DeleteAsync(session, ct) > 0;
            return result;
        }
    }
}
