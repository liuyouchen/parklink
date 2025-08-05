using ParkLink.DataAccess.Data;
using ParkLink.DataAccess.Repository.IRepository;
using ParkLink.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.DataAccess.Repository
{
    public class PostRepository : Repository<Post>, IPostRepository
    {
        public PostRepository(ApplicationDbContext db) : base(db)
        {
        }

        public void Update(Post obj)
        {
            _db.Posts.Update(obj);//使用的是 unitofwork中建立的_db
        }
    }
}
