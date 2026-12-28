

using jwt_authentication_api.Persistence.Entities;
using jwt_authentication_api.Persistence.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace jwt_authentication_api.Persistence.Data.Configurations
{
    public class EquipmentConfiguration : IEntityTypeConfiguration<Equipment>
    {
        public void Configure(EntityTypeBuilder<Equipment> entity)
        {
            entity.HasData(
                
                new Equipment
                {
                    Id = 1,
                    Name = "PowerBank",
                    Category = EquipmentCategory.PowerAndSupport,
                    Status = EquipmentStatus.Available,
                    DepositAmount = 100m
                }
            );
        }
    }
}