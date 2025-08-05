using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using ParkLink.Utility;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.Models.Models
{
    public class AppUser
    {
        [Key]
        [DisplayName("顯示順序")]
        public int Id { get; set; }

        [Required(ErrorMessage = "使用者名稱為必填項目")]
        [StringLength(10,MinimumLength =2, ErrorMessage = "使用者名稱長度應介於2到10個字元")]
        [DisplayName("使用者名稱")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "密碼為必填項目")]
        [MinLength(6, ErrorMessage = "密碼長度至少需 6 個字元")]
        [DisplayName("密碼")]
        public string PasswordHash { get; set; }

        [Required(ErrorMessage = "電子信箱為必填項目")]
        [EmailAddress(ErrorMessage = "請輸入正確的電子信箱格式")]
        [DisplayName("電子郵件")]
        public string Email { get; set; }

        [Required(ErrorMessage = "角色為必填項目")]
        [MaxLength(20, ErrorMessage = "角色名稱不能超過 20 個字元")]
        [DisplayName("角色")]
        public string Role { get; set; } = SD.Member;


        [DisplayName("是否驗證")]
        public bool isConfirm { get; set; }


        [DisplayName("Token")]
        [ValidateNever]
        public string Token { get; set; }


        [DisplayName("圖檔")]
        [ValidateNever]
        public string ImageUrl { get; set; } = "";

        [DisplayName("創立時間")]
        [ValidateNever]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        [ValidateNever]

        public ICollection<ActivityParticipant> JoinedActivities { get; set; }
    }
}
