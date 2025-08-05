using Microsoft.EntityFrameworkCore;
using ParkLink.DataAccess.Data;
using ParkLink.DataAccess.Repository.IRepository;
using ParkLink.Models;
using ParkLink.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.DataAccess.Repository
{
    public class AppUserRepository : Repository<AppUser>, IAppUserRepository
    {
        public AppUserRepository(ApplicationDbContext db) : base(db)
        {
        }

        public void Update(AppUser obj)
        {
            var objFromDb = _db.AppUsers.FirstOrDefault(u => u.Id == obj.Id);
            if(objFromDb != null)
            {
                objFromDb.UserName = obj.UserName;
                objFromDb.Email = obj.Email;
                objFromDb.Role = obj.Role;
                objFromDb.isConfirm = obj.isConfirm;
                objFromDb.CreatedAt = obj.CreatedAt;
            }
            if(!string.IsNullOrEmpty(obj.ImageUrl))
            {
                objFromDb.ImageUrl = obj.ImageUrl;
            }
            if (!string.IsNullOrEmpty(obj.Token))
            {
                objFromDb.Token = obj.Token;
            }if (!string.IsNullOrEmpty(obj.PasswordHash))
            {
                objFromDb.PasswordHash = obj.PasswordHash;
            }
        }
    }
}
