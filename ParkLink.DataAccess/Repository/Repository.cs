using Microsoft.EntityFrameworkCore;
using ParkLink.DataAccess.Data;
using ParkLink.DataAccess.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.DataAccess.Repository
{
    //實作出介面 內部使用DBcontext與DB溝通 透過泛型實作對任何資料表的 CRUD 操作
    public class Repository<T> : IRepository<T> where T : class //依照傳入的T型別來操作該表
    {
        public readonly ApplicationDbContext _db; //已於program.cs註冊 呼叫時產生實例
        protected DbSet<T> dbSet; //根據泛型T 來表示其操作的資料表
        public Repository(ApplicationDbContext db) //依賴注入
        {
            _db = db;
            this.dbSet = _db.Set<T>(); //該方法找到符合T型別的dbset 便可使用dbset操作傳入的資料表
        }

        //使用dbset資料表來存取資料 T表示實體類型
        public void Add(T entity)
        {
            dbSet.Add(entity);
        }

        public T Get(Expression<Func<T, bool>> filter = null,string? includeProperties = null)
        {
            IQueryable<T> query = dbSet;
            query = query.Where(filter);
            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var includeProp in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProp); //include like sql join to query another table
                }
            }
            return query.FirstOrDefault();
        }
        //IEnumberable表示查詢結果的集合<T>表示類別名稱
        public IEnumerable<T> GetAll(Expression<Func<T, bool>>? filter = null, string? includeProperties = null)
        {
            IQueryable<T> query = dbSet;
            if (filter != null)
            {
                query = query.Where(filter);
            }
            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var includeProp in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProp);
                }
            }
            return query.ToList();
        }

        public void Remove(T entity)
        {
            dbSet.Remove(entity);
        }

        public void RemoveRange(IEnumerable<T> entity)
        {
            dbSet.RemoveRange(entity);
        }
    }
}

//public T Get(Expression<Func<T, bool>> filter, string? includeProperties = null)
//{
//    IQueryable<T> query = dbSet;
//    query = query.Where(filter);
//    if (!string.IsNullOrEmpty(includeProperties))
//    {
//        foreach (var includeProp in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
//        {
//            query = query.Include(includeProp); //include like sql join to query another table
//        }
//    }
//    return query.FirstOrDefault();
//}
////iquerable recieve query result

//public IEnumerable<T> GetAll(Expression<Func<T, bool>>? filter = null, string? includeProperties = null)
//{
//    IQueryable<T> query = dbSet;
//    if (filter != null)
//    {
//        query = query.Where(filter);
//    }
//    if (!string.IsNullOrEmpty(includeProperties))
//    {
//        foreach (var includeProp in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
//        {
//            query = query.Include(includeProp);
//        }
//    }
//    return query.ToList();
//}
