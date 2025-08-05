using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.Models.Models
{
    public class Collect
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [Display(Name = "收藏時間")]
        public DateTime CreateAt { get; set; } = DateTime.Now;
        [ValidateNever]
        public int UserId { get; set; }
        [ValidateNever]
        public AppUser User { get; set; }
        [ValidateNever]
        public int ParkId { get;set; }
        [ValidateNever]
        public Park Park { get;set; }

    }
}
