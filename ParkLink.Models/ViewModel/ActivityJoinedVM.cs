using ParkLink.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.Models.ViewModel
{
    public class ActivityJoinedVM
    {
        public Activity Activity { get; set; }
        public bool isJoined { get; set; }
        public int JoinCount { get; set; }
    }
}
