using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using ParkLink.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.Models.ViewModel
{
    public class CheckParkVM
    {
        [ValidateNever]
        public int SelectedParkId { get; set; }
        [ValidateNever]
        public List<string> Sort { get; set; }
        [ValidateNever]
        public Dictionary<string, List<Park>> ParksBySort { get; set; }
        public Check Check { get; set; }
    }
}
