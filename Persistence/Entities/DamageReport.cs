using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using jwt_authentication_api.Persistence.Entities.Enums;

namespace jwt_authentication_api.Persistence.Entities
{
    public class DamageReport
    {   
        [Key]
        public int Id { get; set; }
        public int BookingId { get; set; }
        public Booking Booking { get; set; } = null!;
        
        [Required, StringLength(200)]
        public string Description { get; set; } = null!;
        
        public byte? [] Photos { get; set; } = null!;
        
        [Required,Range(0.01, double.MaxValue)]
        public decimal AssessedCost { get; set; }
        
        [Required]
        public DamageReportStatus ReportStatus { get; set; }



    }
}