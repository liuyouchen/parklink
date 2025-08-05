using ParkLink.DataAccess.Data;
using ParkLink.DataAccess.Repository.IRepository;
using ParkLink.Models;
using ParkLink.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.DataAccess.Repository
{
    public class CollectRepository : Repository<Collect>, ICollectRepository
    {
        public CollectRepository(ApplicationDbContext db) : base(db)
        {
        }

        public void Update(Collect obj)
        {
            _db.Collects.Update(obj);//使用的是 unitofwork中建立的_db
        }
    }
}
