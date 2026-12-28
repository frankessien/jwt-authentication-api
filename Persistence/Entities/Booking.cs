
using System.ComponentModel.DataAnnotations;
using jwt_authentication_api.Persistence.Entities.Enums;

namespace jwt_authentication_api.Persistence.Entities
{
    public class Booking
    {   
        [Key]
        public int Id { get; set; }
        public int EquipmentId { get; set; }
        public Equipment Equipment { get; set; } = null!;
        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public BookingStatus Status { get; set; }
        public ICollection<DamageReport> DamageReports = [];
    }
}