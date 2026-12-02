using GymManagmentSystem.Entities;

namespace GymManagmentSystem.Repsoitories.Contract
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);

        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdatedAsync(CancellationToken ct);
        
    }
}
