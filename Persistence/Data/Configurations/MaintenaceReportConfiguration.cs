

using jwt_authentication_api.Persistence.Entities;
using jwt_authentication_api.Persistence.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace jwt_authentication_api.Persistence.Data.Configurations
{
    public class MaintenaceReportConfiguration :IEntityTypeConfiguration<MaintenanceRecord>
    {
        public void Configure(EntityTypeBuilder<MaintenanceRecord> entity)
        {
            entity.HasOne(m => m.Equipment)
            .WithMany(e => e.MaintenanceLogs)
            .HasForeignKey(m => m.EquipmentId)
            .OnDelete(DeleteBehavior.Cascade); 

            entity.HasData(
                new MaintenanceRecord
                {
                    Id = 1,
                    EquipmentId = 1,
                    Description = "This is a maintenance report",
                    ReportedAt = DateTime.UtcNow,
                    ResolvedAt = null,
                    Cost = 1000m
                }
            );
        }
    }
}