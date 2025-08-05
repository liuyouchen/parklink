using ParkLink.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.Models.ViewModel
{
    public class MemberPageVM
    {
        public List<Activity> HotActivities { get; set; }
        public List<Check> RecentCheckIns { get; set; }
        public List<Activity> JoinedActivities { get; set; }
    }
}
