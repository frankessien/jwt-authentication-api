

using jwt_authentication_api.Persistence.Entities;
using jwt_authentication_api.Persistence.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace jwt_authentication_api.Persistence.Data.Configurations
{
    public class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> entity)
        {
            entity.HasKey(b => b.Id);
            entity.HasOne(b => b.Member)
            .WithMany(m => m.Bookings)
            .HasForeignKey(b => b.MemberId)
            .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(b => b.Equipment)
            .WithMany(e => e.Bookings)
            .HasForeignKey(b => b.EquipmentId)
            .OnDelete( DeleteBehavior.Restrict);
            
            entity.Property(b => b.StartDate)
            .IsRequired();
            entity.Property(b => b.EndDate)
            .IsRequired();
            entity.Property(b => b.Status)
            .IsRequired();

            entity.HasData(
                new Booking
                {
                    Id = 1,
                    EquipmentId = 1,
                    MemberId = 1,
                    StartDate = DateTime.UtcNow,
                    EndDate = DateTime.UtcNow.AddDays(7),
                    Status = BookingStatus.Confirmed
                }
            );
        }
    }
}