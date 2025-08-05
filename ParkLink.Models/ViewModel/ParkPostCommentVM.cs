using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using ParkLink.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.Models.ViewModel
{
    public class ParkPostCommentVM
    {
        //貼文的detail頁面 顯示公園基本資料外 在顯示貼文及留言
        public Park park { get; set; }
        [ValidateNever]
        public Score score { get; set; }
        public List<Post> posts { get; set; }
        public List<Comment> comments { get; set; }
    }
}
