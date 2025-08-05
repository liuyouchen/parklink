using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.DataAccess.Repository.IRepository
{
    //定義所有CRUD功能的傳入傳出型態
    public interface IRepository<T> where T : class //泛型約束 依照T傳入型別不同操作不同表
    {
        //IQueryable vs IEnumerable	延遲查詢 vs 即時結果
        //Expression<Func<T, bool>>	條件式表達式（例如 x => x.Id == 1）	等於 SQL 的 where 查詢條件
        IEnumerable<T> GetAll(Expression<Func<T, bool>> filter = null, string includeProperties = null);
        T Get(Expression<Func<T, bool>> filter,string includeProperties = null);
        void Add(T entity);
        void Remove(T entity);
        void RemoveRange(IEnumerable<T> entity);
    }
}
