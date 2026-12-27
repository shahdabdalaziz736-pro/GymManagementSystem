using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(U => U.Name)
             .HasColumnType("varchar")
             .HasMaxLength(50);

            builder.Property(U => U.Phone)
             .HasColumnType("varchar")
             .HasMaxLength(11);

            builder.HasIndex(U => U.Email)
                .IsUnique();

            builder.HasIndex(U => U.Phone)
                .IsUnique();

            builder.ToTable(TB =>
            {
                TB.HasCheckConstraint("CK_Email", "Email LIKE '_%@_%._%'");
                TB.HasCheckConstraint("CK_Phone","LEN(Phone) = 11 AND (Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%')");

            });

            builder.ComplexProperty(U => U.Address);

        }
    }
}
