using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class SessionConfigurations : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(S => S.CreatedAt)
                .HasDefaultValueSql("GetDate()");

            builder.Property(S => S.BookedCount)
                .HasDefaultValue(0);

            builder.ToTable(TB =>
            {
                TB.HasCheckConstraint("CK_Capacity", "Capacity BETWEEN 1 AND 25");
                TB.HasCheckConstraint("CK_EndDate", "EndDate > StartDate");

                TB.HasCheckConstraint("CK_BookedCount", "BookedCount >= 0 AND BookedCount <= Capacity");
            });

            builder.HasIndex(S => new { S.TrainerId, S.StartDate, S.EndDate });
        }
    }
}
