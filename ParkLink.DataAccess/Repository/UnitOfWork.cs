using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using ParkLink.DataAccess.Data;
using ParkLink.DataAccess.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkLink.DataAccess.Repository
{
    //實作 IUnitOfWork 統一管理所有 Repository 的實體 集中控制資料存取
    public class UnitOfWork : IUnitOfWork
    {
        private ApplicationDbContext _db;
        public IPostRepository Post { get; private set; }
        public IParkRepository Park { get; private set; }
        public IAirRepository Air { get; private set; }
        public IAppUserRepository AppUser { get; private set; }
        public ICommentRepository Comment { get; private set; }
        public ICollectRepository Collect { get; private set; }
        public ICheckRepository Check { get; private set; }
        public IScoreRepository Score { get; private set; }
        public ISortRepository Sort { get; private set; }
        public IActivityRepository Activity { get; private set; }
        public IActivityParticipantRepository ActivityParticipant { get; private set; }
        public ApplicationDbContext Context => _db;
        // 建構子中手動建立所有 Repository 實例 並共用同一個 ApplicationDbContext
        public UnitOfWork(ApplicationDbContext db)
        {//建構子 建構時產生以下實例 各種repository 就不用再一一建立啦~
            _db = db;
            Post = new PostRepository(_db);
            Park = new ParkRepository(_db);
            Air = new AirRepository(_db);
            AppUser = new AppUserRepository(_db);
            Comment = new CommentRepository(_db);
            Collect = new CollectRepository(_db);
            Check = new CheckRepository(_db);
            Score = new ScoreRepository(_db);
            Sort = new SortRepository(_db);
            Activity = new ActivityRepository(_db);
            ActivityParticipant = new ActivityParticipantRepository(_db);
        }
        public void Save()
        {
            _db.SaveChanges();
        }
    }
}
