using Gym_Management_System.DbContexts;
using Gym_Management_System.Entities;
using Gym_Management_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management_System.Repositories.Classes
{
    public class PlanRepositiry : IplanRepository
    {
        //private GymDbContexts _dbContext = new(); dont write like this
        private readonly GymDbContexts _dbContexts;

        public PlanRepositiry(GymDbContexts dbContexts)
                {
            _dbContexts = dbContexts;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContexts.Plans.AsNoTracking().ToListAsync();
        }

        public async Task<Plan?> GetPlanByIDAsync(int id, CancellationToken ct = default)
        {
            return await _dbContexts.Plans.FindAsync([id], cancellationToken: ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContexts.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {

                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
