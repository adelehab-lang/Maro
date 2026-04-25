using Microsoft.EntityFrameworkCore;

namespace Canteen_Order_Management_System.Models
{
    public class AppDbContextes : DbContext
    {
        public AppDbContextes(DbContextOptions<AppDbContextes> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<FoodItem> FoodItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        { 
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Staff)
                .WithMany(s => s.Orders)
                .HasForeignKey(o => o.StaffId)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<Staff>()
                .HasOne(s => s.User)
                .WithMany(u => u.Staffs)
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<FoodItem>()
                .HasOne(f => f.User)
                .WithMany(u => u.FoodItems)
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
