using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkLink.Models;
using ParkLink.Models.Models;

namespace ParkLink.DataAccess.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<Post> Posts { get; set; }
        public DbSet<Park> Parks { get; set; }
        public DbSet<Air> Airs { get; set; }
        public DbSet<AppUser> AppUsers { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Collect> Collects { get; set; }
        public DbSet<Check> Checks { get; set; }
        public DbSet<Score> Scores { get; set; }
        public DbSet<Sort> Sorts { get; set; }
        public DbSet<Activity> Activities { get; set; }
        public DbSet<ActivityParticipant> ActivityParticipants { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AppUser>().HasData(
                new AppUser { Id = 1, UserName = "user1", PasswordHash = "111122222", Email = "yyaa@gmail.com", Role = "Member", Token = "nejrger", isConfirm = true,ImageUrl = "", CreatedAt = DateTime.Parse("2025-05-26 17:00:00") }
            );

            modelBuilder.Entity<Park>().HasData(
                new Park { Id = 1, pm_Latitude = "1", pm_Longitude = "1", pm_name = "1", pm_overview = "1", LastUpdated = DateTime.Parse("2025-05-26 17:00:00") }
            );

            modelBuilder.Entity<Post>().HasData(
                new Post { Id = 1, Title = "1", Content = "1", ImageUrl = "1", CreatedAt = DateTime.Parse("2025-05-26 17:00:00"), UserId = 1, ParkId = 1 }
            );
            modelBuilder.Entity<Comment>().HasData(
                new Comment { Id = 1, Content = "1",CreatedAt = DateTime.Parse("2025-05-26 17:00:00"),PostId = 1,UserId = 1}    
            );
            modelBuilder.Entity<Collect>().HasData(
                new Collect { Id = 1, CreateAt = DateTime.Parse("2025-05-26 17:00:00"), UserId = 1, ParkId = 1 }
            );
            modelBuilder.Entity<Check>().HasData(
                new Check { Id = 1,Mood = 1,Activity = "跑步",Weather = 25,Note = "hi",IsPublic = true, Image = "",CheckInTime = DateTime.Parse("2025-06-5 17:00:00"),UserId = 1,ParkId = 1 }
            );
            modelBuilder.Entity<Score>().HasData(
                new Score { Id = 1, Cleanliness  = 1, Comfort  = 1, Aesthetic  = 1, Convenience  = 1, Safety  = 1, CreatedAt  = DateTime.Parse("2025-06-7 17:00:00"),UserId = 1,ParkId = 1 }
            );
            modelBuilder.Entity<Sort>().HasData(
                new Sort { Id = 1, Sortname = "生態",ParkId = 1}
            );
            modelBuilder.Entity<Activity>().HasData(
                new Activity { Id = 1,Title = "你好", Description = "大家好",StartTime = DateTime.Parse("2025-06-7 17:00:00") ,EndTime = DateTime.Parse("2025-06-27 17:00:00"),MaxParticipants = 10,CreatedAt = DateTime.Parse("2025-06-20 17:00:00"),UserId = 1,ParkId = 1 }
            );
            modelBuilder.Entity<ActivityParticipant>().HasData(
                new ActivityParticipant{Id = 1,ActivityId = 1,UserId = 1, IsCanceled = false,JoinedAt = new DateTime(2025, 7, 10, 10, 0, 0)}
            );
            //設定預設刪除為限制刪除 以免因聯級刪除造成 路徑循環(兩張表同時刪同一筆 將某一張表設定為不動作)
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.AppUser)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ActivityParticipant>()
                 .HasOne(ap => ap.User)
                 .WithMany(u => u.JoinedActivities)
                 .HasForeignKey(ap => ap.UserId)
                 .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ActivityParticipant>()
                .HasOne(ap => ap.Activity)
                .WithMany(a => a.ParticipantsUser)
                .HasForeignKey(ap => ap.ActivityId)
                .OnDelete(DeleteBehavior.Restrict);

            // Activity → AppUser
            modelBuilder.Entity<Activity>()
                .HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // ActivityParticipant → AppUser
            modelBuilder.Entity<ActivityParticipant>()
                .HasOne(ap => ap.User)
                .WithMany(u => u.JoinedActivities)
                .HasForeignKey(ap => ap.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // ActivityParticipant → Activity
            modelBuilder.Entity<ActivityParticipant>()
                .HasOne(ap => ap.Activity)
                .WithMany(a => a.ParticipantsUser)
                .HasForeignKey(ap => ap.ActivityId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
