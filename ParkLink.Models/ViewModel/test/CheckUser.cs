using ParkLink.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.Models.ViewModel.test
{
    public class CheckUser
    {
        public IEnumerable<Check> Check { get; set; }
        public AppUser User { get; set; }
    }
}
