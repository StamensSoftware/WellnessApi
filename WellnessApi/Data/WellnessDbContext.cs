using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WellnessApi.Dtos;
using WellnessApi.Models;

namespace WellnessApi.Data
{
    public class WellnessDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
    {

        public DbSet<Challenges> Challenges { get; set; }
        public DbSet<ProgressEntries> ProgressEntries { get; set; }



        public WellnessDbContext(DbContextOptions<WellnessDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Challenges>()
               .HasOne(t => t.Creator)
               .WithMany(u => u.Challenges)
               .HasForeignKey(t => t.CreatorID)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LeaderboardEntry>()
               .HasOne(t => t.User)
               .WithMany(u => u.LeaderboardEntries)
               .HasForeignKey(t => t.ParticipantId)
               .OnDelete(DeleteBehavior.NoAction);

            //modelBuilder.Entity<LeaderboardEntry>().HasNoKey();

            var userRoleId = Guid.NewGuid();
            var adminRoleId = Guid.NewGuid();
            var superAdminRoleId = Guid.NewGuid();

            modelBuilder.Entity<IdentityRole<Guid>>().HasData(
                new IdentityRole<Guid>
                {
                    Id = userRoleId,
                    Name = "User",
                    NormalizedName = "USER"
                },
                new IdentityRole<Guid>
                {
                    Id = adminRoleId,
                    Name = "Admin",
                    NormalizedName = "ADMIN"
                }
            );
        }
    }
    }
