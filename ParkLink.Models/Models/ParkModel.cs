using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.Models.Models
{
    public class Park
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string pm_name { get; set; }
        public string pm_overview { get; set; }
        public string pm_Longitude { get; set; }
        public string pm_Latitude { get; set; }
        public DateTime LastUpdated { get; set; }


    }
}
