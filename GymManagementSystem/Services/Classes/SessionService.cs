using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Sessions;

namespace GymManagementSystem.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepo;
        private readonly ITrainerRepository _trainerRepo;
        private readonly IMapper _mapper;

        public SessionService(ISessionRepository sessionRepo, ITrainerRepository trainerRepo, IMapper mapper)
        {
            _sessionRepo = sessionRepo;
            _trainerRepo = trainerRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepo.GetAllSessionsWithTrainerAsync(ct);
            return _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepo.GetSessionWithTrainerAsync(id, ct);

            return session is null ? null : _mapper.Map<SessionViewModel>(session);
        }

        public async Task<IEnumerable<TrainerSelectListViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<TrainerSelectListViewModel>>(trainers);
        }

        public async Task<(bool IsSuccess, string? Error)> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.FirstOrDefaultAsync(T => T.Id == model.TrainerId, true, ct);
            if (trainer is null)
                return (false, "The selected trainer doesn't exist");

            if (await HasTrainerConflictAsync(model.TrainerId, model.StartDate, model.EndDate, null, ct))
                return (false, "This trainer already has a session at this time");

            trainer.UpdatedAt = DateTime.Now;

            var session = _mapper.Map<Session>(model);

            var result = await _sessionRepo.AddAsync(session, ct);

            return result > 0 ? (true, null) : (false, "Failed to create the session");
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepo.FirstOrDefaultAsync(S => S.Id == id, false, ct);

            if (session is null || session.StartDate <= DateTime.Now)
                return null;

            return _mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<(bool IsSuccess, string? Error)> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _sessionRepo.FirstOrDefaultAsync(S => S.Id == id, true, ct);

            if (session is null)
                return (false, "Session not found");

            if (session.StartDate <= DateTime.Now)
                return (false, "Only upcoming sessions can be edited");

            var trainer = await _trainerRepo.FirstOrDefaultAsync(T => T.Id == model.TrainerId, true, ct);
            if (trainer is null)
                return (false, "The selected trainer doesn't exist");

            if (await HasTrainerConflictAsync(model.TrainerId, model.StartDate, model.EndDate, id, ct))
                return (false, "This trainer already has a session at this time");

            trainer.UpdatedAt = DateTime.Now;

            _mapper.Map(model, session);
            session.UpdatedAt = DateTime.Now;

            var result = await _sessionRepo.UpdateAsync(ct);

            return result > 0 ? (true, null) : (false, "Failed to update the session");
        }

        public async Task<(bool IsSuccess, string? Error)> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepo.FirstOrDefaultAsync(S => S.Id == id, true, ct);

            if (session is null)
                return (false, "Session not found");

            var now = DateTime.Now;
            if (session.StartDate <= now && session.EndDate > now)
                return (false, "An ongoing session can't be deleted");

            var result = await _sessionRepo.DeleteAsync(session, ct);

            return result > 0 ? (true, null) : (false, "Failed to delete the session");
        }

        private Task<bool> HasTrainerConflictAsync(int trainerId, DateTime start, DateTime end, int? excludedSessionId, CancellationToken ct)
        {
            return _sessionRepo.AnyAsync(S =>
                S.TrainerId == trainerId &&
                S.Id != excludedSessionId &&
                S.StartDate < end &&
                S.EndDate > start, ct);
        }
    }
}
