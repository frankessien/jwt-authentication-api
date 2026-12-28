using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace jwt_authentication_api.Persistence.Entities
{
    public class MaintenanceRecord
    {   
        [Key]
        public int Id { get; set; }
        public int EquipmentId { get; set; }
        public Equipment Equipment { get; set; } = null!;

        [Required, StringLength(200)]
        public string Description { get; set; } = null!;
        public DateTime ReportedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }

        [Required,Range(0.01,double.MaxValue)]
        public decimal Cost { get; set; }

    }
}