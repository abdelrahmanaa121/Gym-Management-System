using Gym_Management_System.Entities;

namespace Gym_Management_System.Repositories.Interfaces
{
    public interface IplanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
        Task<Plan?> GetPlanByIDAsync(int id,CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);

    }
}
