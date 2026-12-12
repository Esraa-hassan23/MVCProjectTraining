using AutoMapper;
using MVC02.Entities;
using MVC02.Interfaces;
using MVC02.Repository;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Session;

namespace MVC02.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly IMapper _mapper;

        public SessionService( ISessionRepository sessionRepository,IMapper mapper)
        {
            _sessionRepository = sessionRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions =await _sessionRepository.GetAllAsync(ct);

            var viewModel = _mapper.Map<IEnumerable<Session>, IEnumerable<SessionViewModel>>(sessions);

            return viewModel;
        }
    }
}
