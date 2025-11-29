using Microsoft.EntityFrameworkCore;
using TaskManagementDemo.Models;

namespace TaskManagementDemo.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TodoTask> TodoTasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data mẫu
            modelBuilder.Entity<TodoTask>().HasData(
                new TodoTask
                {
                    Id = 1,
                    Title = "Hoàn thành presentation .NET",
                    Description = "Chuẩn bị slides và demo cho buổi thuyết trình",
                    IsCompleted = false,
                    Priority = "High",
                    DueDate = DateTime.Now.AddDays(2)
                },
                new TodoTask
                {
                    Id = 2,
                    Title = "Học Entity Framework Core",
                    Description = "Tìm hiểu về ORM và database migrations",
                    IsCompleted = true,
                    Priority = "Medium",
                    DueDate = DateTime.Now.AddDays(-1)
                }
            );
        }
    }
}