using Gym_Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Management_System.Configurations
{
    public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name).HasColumnType("varchar").HasMaxLength(11);
            builder.ComplexProperty(x => x.Address);
            builder.HasIndex(c => c.Email).IsUnique();
            builder.HasIndex(c => c.Phone).IsUnique();
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("GymUser_EmailCheck", "Email Like '_%@_%._' ");
                t.HasCheckConstraint("GymUser_PhoneCheck", "LEN(Phone)=11 And (Phone Like '010%' OR Phone Like '011%' OR Phone Like '012%' OR Phone Like '015%')");
            });
        }
    }
}
