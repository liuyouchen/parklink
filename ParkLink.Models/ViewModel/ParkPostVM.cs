using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using ParkLink.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.Models.ViewModel
{
    public class ParkPostVM
    {
        //點擊公園時 顯示該公園資訊以及貼文表單以供上傳貼文
        [ValidateNever]
        public Park park { get; set; }
        public Post post { get; set; }
    }
}
