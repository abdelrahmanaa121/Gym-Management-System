using Gym_Management_System.DbContexts;
using Gym_Management_System.Entities;
using Gym_Management_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Management_System.Repositories.Classes
{
    public class MemberShipRepository : IMemberShipRepository
    {
        private readonly GymDbContexts _gymDbContexts;

        public MemberShipRepository(GymDbContexts gymDbContexts)
                {
                      _gymDbContexts = gymDbContexts;
                }
        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default)
        {
            return await _gymDbContexts.MemberShips.AnyAsync(predicate, ct);
        }
    }
}
