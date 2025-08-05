using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using ParkLink.Models.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkLink.Models
{
    public class Post
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "標題為必填欄位")]
        [StringLength(10,MinimumLength = 2 ,ErrorMessage = "標題長度應介於2到10個字元")]
        [Display(Name = "標題")]
        public string Title { get; set; }

        [Required(ErrorMessage = "內容為必填欄位")]
        [StringLength(2000, ErrorMessage = "內容長度不能超過 2000 字")]
        [Display(Name = "內容")]
        public string Content { get; set; }

        [Display(Name = "圖片連結")]
        [ValidateNever]
        public string? ImageUrl { get; set; }

        [Display(Name = "建立時間")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "使用者 ID")]
        public int UserId { get; set; }

        [ValidateNever]
        public AppUser User { get; set; }

        [Display(Name = "公園 ID")]
        public int ParkId { get; set; }

        [ValidateNever]
        public Park Park { get; set; }

    }
}
