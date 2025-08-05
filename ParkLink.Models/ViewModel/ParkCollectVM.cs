using ParkLink.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.Models.ViewModel
{
    public class ParkCollectVM
    {
        //公園列表 所有公園以及該使用者的所有收藏 一併顯示
        public List<Park> parks { get; set; }
        public List<int> collects { get; set; }
    }
}
