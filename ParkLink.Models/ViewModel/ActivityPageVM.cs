using ParkLink.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.Models.ViewModel
{
    public class ActivityPageVM
    {
        //VM中包含 所有活動(參加人數統計) 參加的活動(包含外鍵) 還有一個活動物件
        public List<ActivityJoinedVM> AllActivities { get; set; }
        public List<ActivityParticipant> JoinedActivities { get; set; }
        public Activity CreateActivity { get; set; }
    }
}
