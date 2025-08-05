using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.Models.Models
{
    public class Activity
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "自數應於100字以內")]
        public string Description { get; set; }
        [Required]
        public DateTime StartTime { get; set; }
        [Required]
        public DateTime EndTime { get; set; }
        [Range(1,100)]
        public int MaxParticipants { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int UserId { get; set; }
        [ValidateNever]
        public AppUser User { get; set; }
        public int ParkId { get; set; }
        [ValidateNever]
        public Park Park { get; set; }
        [ValidateNever]
        public ICollection<ActivityParticipant> ParticipantsUser { get; set; }
    }
}