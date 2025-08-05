using ParkLink.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.Models.ViewModel.test
{
    public class ParkAirVM
    {
        public List<Park> Parks { get; set; }
        public List<Air> Airs { get; set; }
        public HashSet<int> IsCollected { get; set; }
    }
}
