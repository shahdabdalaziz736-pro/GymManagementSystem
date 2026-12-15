using GymManagementSystem.ViewModels.Sessions;

namespace GymManagementSystem.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);

        Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default);

        Task<IEnumerable<TrainerSelectListViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default);

        Task<(bool IsSuccess, string? Error)> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default);

      
        Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default);

        Task<(bool IsSuccess, string? Error)> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default);

        Task<(bool IsSuccess, string? Error)> DeleteSessionAsync(int id, CancellationToken ct = default);
    }
}
