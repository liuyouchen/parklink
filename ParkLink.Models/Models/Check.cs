using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.Models.Models
{
    public class Check
    {
        [Key]
        public int Id { get; set; }

        [Range(0, 5)]
        public int Mood { get; set; }
        public string? Activity { get; set; }
        public int Weather { get; set; }
        public string? Note { get; set; }
        public bool IsPublic { get; set; }
        [ValidateNever]
        public string? Image { get; set; }
        [Required]
        public DateTime CheckInTime { get; set; }
        public int UserId { get; set; }
        [ValidateNever]
        public AppUser User { get; set; }
        public int ParkId { get; set; }
        [ValidateNever]
        public Park Park { get; set; }
    }
}
