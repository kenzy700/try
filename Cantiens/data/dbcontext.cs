using Cantiens.Models;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace Cantiens.data
{
    public class dbcontext : DbContext
    {
      

        public DbSet<User>users{get;set;}
        public DbSet<Staff>staffs{get;set;}
        public DbSet<FoodItem>fooditems{get;set;}
        public DbSet<Order>orders{get;set;}

        public dbcontext(DbContextOptions options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasMany(a=>a.staffs).WithOne(k=>k.user).HasForeignKey(ak=>ak.UserId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<User>().HasMany(a=>a.orders).WithOne(k=>k.user).HasForeignKey(ak=>ak.UserId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<User>().HasMany(a=>a.foodItems).WithOne(k=>k.user).HasForeignKey(ak=>ak.UserId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<FoodItem>().HasMany(a=>a.orders).WithOne(k=>k.FoodItem).HasForeignKey(ak=>ak.FoodItemId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Staff>().HasMany(a=>a.orders).WithOne(k=>k.staff).HasForeignKey(ak=>ak.StaffId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
