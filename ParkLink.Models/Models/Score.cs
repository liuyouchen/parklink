using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.Models.Models
{
    public class Score
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [Range(1, 5)]
        public int Cleanliness { get; set; }

        [Range(1, 5)]
        public int Comfort { get; set; }

        [Range(1, 5)]
        public int Aesthetic { get; set; }

        [Range(1, 5)]
        public int Convenience { get; set; }

        [Range(1, 5)]
        public int Safety { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required]
        public int UserId { get; set; }
        [ValidateNever]
        public AppUser User { get; set; }

        [Required]
        public int ParkId { get; set; }
        [ValidateNever]
        public Park Park { get; set; }
    }
}
