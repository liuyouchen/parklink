using ParkLink.DataAccess.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.DataAccess.Repository.IRepository
{
    //建立存取窗口 存取所有資料表 統一管理 每當controller建立unitofwork時 透過這個存取窗口 可以調動各個repository進行資料存取
    //unitofwork.Post.add(postobj);
    public interface IUnitOfWork
    {
        IPostRepository Post { get; }
        IParkRepository Park { get; }
        IAirRepository Air { get; }
        IAppUserRepository AppUser { get; }
        ICommentRepository Comment { get; }
        ICollectRepository Collect { get; }
        ICheckRepository Check { get; }
        IScoreRepository Score { get; }
        ISortRepository Sort { get; }
        IActivityRepository Activity { get; }
        IActivityParticipantRepository ActivityParticipant { get; }
        ApplicationDbContext Context { get; }

        void Save();
    }
}
