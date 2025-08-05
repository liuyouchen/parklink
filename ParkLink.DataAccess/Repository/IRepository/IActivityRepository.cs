using ParkLink.Models;
using ParkLink.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.DataAccess.Repository.IRepository
{
    public interface IActivityRepository : IRepository<Activity>
    {
        void Update(Activity obj);
    }
}
