using Microsoft.EntityFrameworkCore;
using BurgerKingRus.Models;

namespace BurgerKingRus.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Пустой конструктор для миграций
        public AppDbContext() { }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<StopList> StopLists { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<RepairRequest> RepairRequests { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=localhost;Database=BurgerKingDB;Trusted_Connection=True;TrustServerCertificate=true;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Правильное конфигурирование отношений в EF Core
            modelBuilder.Entity<StopList>()
                .HasOne(sl => sl.Product)
                .WithMany()
                .HasForeignKey(sl => sl.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Schedule>()
                .HasOne(s => s.Employee)
                .WithMany()
                .HasForeignKey(s => s.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Начальные данные
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Password = "admin123",
                    FullName = "Администратор",
                    Role = "Admin",
                    Email = "admin@burgerking.ru"
                }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Воппер", Category = "Бургеры", Price = 5.99m },
                new Product { Id = 2, Name = "Чизбургер", Category = "Бургеры", Price = 2.99m }
            );
        }
    }
}