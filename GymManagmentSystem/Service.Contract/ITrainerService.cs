using GymManagmentSystem.ViewModels.TrainerViewModels;

namespace GymManagmentSystem.Service.Contract
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllAsync(CancellationToken ct = default);
        Task<TrainerViewModel?> GetDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default);
        Task<UpdateTrainerViewModel?>GetTrainerToUpdate(int id, CancellationToken ct = default);
        Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel model, CancellationToken ct = default);
        Task<bool>DeleteTrainerAsync(int id, CancellationToken ct = default);

    }
}
