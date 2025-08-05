using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.Models.Models
{
    public class Air
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string sitename { get; set; }
        public string aqi { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public DateTime LastUpdated { get; set; }

    }
}
