using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.Models.Models
{
    public class Sort
    {
        [Key]
        public int Id { get; set; }
        public string Sortname { get; set; } = "生態";
        public int ParkId { get; set; }
        public Park Park { get; set; }
    }
}
