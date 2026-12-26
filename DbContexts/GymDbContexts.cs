using Gym_Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Gym_Management_System.DbContexts
{
    public class GymDbContexts:DbContext
    {
        /*protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=GymDb;Trusted_Connection=true;TrustServerCertificate=True");
        }*/
        public GymDbContexts(DbContextOptions<GymDbContexts> options):base(options)
                {
                    
                }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.ApplyConfigurationsFromAssembly(typeof(GymDbContexts).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        #region Dbset
        public DbSet<Member> members { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<MemberShip> MemberShips { get; set; }
        #endregion
    }
}
