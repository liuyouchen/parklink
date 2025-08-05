using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.Models.Models
{
    public class ActivityParticipant
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }
        public AppUser User { get; set; }

        [Required]
        public int ActivityId { get; set; }
        public Activity Activity { get; set; }

        public DateTime JoinedAt { get; set; } = DateTime.Now;

        public bool IsCanceled { get; set; } = false;

        public int? Score { get; set; }

        public string? Comment { get; set; }
    }
}
