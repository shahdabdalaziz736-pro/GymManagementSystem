using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class BookingConfigurations : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.Property(B => B.CreatedAt)
                .HasDefaultValueSql("GetDate()");

            builder.HasIndex(B => new { B.SessionId, B.MemberId })
                .IsUnique();

            builder.HasOne(B => B.Session)
                .WithMany(S => S.Bookings)
                .HasForeignKey(B => B.SessionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(B => B.Member)
                .WithMany()
                .HasForeignKey(B => B.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
