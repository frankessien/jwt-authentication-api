using System.ComponentModel.DataAnnotations;
using jwt_authentication_api.Persistence.Entities.Enums;
namespace jwt_authentication_api.Persistence.Entities
{
    public class Equipment
    {   
        [Key]
        public int Id { get; set; }
        
        [Required,MaxLength(100)]
        public string Name { get; set; } = null!;

        [Required]
        public EquipmentCategory Category { get; set; }
        
        [Required]
        public EquipmentStatus Status { get; set; }
        
        [Required,Range(0.01, double.MaxValue)]
        public decimal DepositAmount { get; set;}
        
        public ICollection<MaintenanceRecord> MaintenanceLogs = [];
        public ICollection<Booking> Bookings = [];
        
        
    }
}