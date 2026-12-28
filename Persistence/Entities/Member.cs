using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using jwt_authentication_api.Persistence.Entities.Enums;

namespace jwt_authentication_api.Persistence.Entities
{
    public class Member
    {   
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;
        
        public string Profile { get; set; } = null!;
        
        [Required]
        public MembershipTeir MemebershipTeir { get; set; } 
        public ICollection<Booking> Bookings = [];
    }
}