using jwt_authentication_api.Persistence.Entities;
using jwt_authentication_api.Persistence.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace jwt_authentication_api.Persistence.Data.Configurations
{
    public class DamageReportConfiguration : IEntityTypeConfiguration<DamageReport>
    {
        public void Configure(EntityTypeBuilder<DamageReport> entity)
        {
            entity.HasOne(d => d.Booking)
            .WithMany(b => b.DamageReports)
            .HasForeignKey(d => d.BookingId)
            .OnDelete(DeleteBehavior.Cascade);

            entity.HasData(
                new DamageReport
                {
                    Id = 1,
                    BookingId = 1,
                    Description = "This is a booking",
                    Photos = null!,
                    AssessedCost = 5000m,
                    ReportStatus = DamageReportStatus.Open

                }
            );
        }
    }
}