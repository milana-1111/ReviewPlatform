using Microsoft.EntityFrameworkCore;
using ReviewPlatform.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace ReviewPlatform.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        public DbSet<Role> Roles { get; set; }

        public DbSet<PlaceProduct> PlacesProducts { get; set; }

        public DbSet<Review> Reviews { get; set; }

        public DbSet<ModerationLog> ModerationLogs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;
                  Database=ReviewPlatformDB;
                  Trusted_Connection=True;
                  TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.PlaceProduct)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.PlaceProductId);

            modelBuilder.Entity<ModerationLog>()
                .HasOne(m => m.Moderator)
                .WithMany(u => u.ModerationLogs)
                .HasForeignKey(m => m.ModeratorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
