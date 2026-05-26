using Microsoft.EntityFrameworkCore;
using SchoolManager.Models;

namespace SchoolManager.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                context.Database.EnsureCreated();

                if (!context.Students.Any())
                {
                    context.Students.AddRange(
                        new Student { Name = "Alice Johnson", Gender = "Female", DateOfBirth = new DateTime(2000, 1, 1), Email = "alice@example.com", PhoneNumber = "123-456-7890" },
                        new Student { Name = "Bob Smith", Gender = "Male", DateOfBirth = new DateTime(1999, 2, 2), Email = "bob@example.com", PhoneNumber = "234-567-8901" },
                        new Student { Name = "Charlie Brown", Gender = "Male", DateOfBirth = new DateTime(2001, 3, 3), Email = "charlie@example.com", PhoneNumber = "345-678-9012" }
                    );
                }

                if (!context.Courses.Any())
                {
                    context.Courses.AddRange(
                        new Course { Title = "Mathematics", Description = "Basic Mathematics", Credits = 3, DateCreated = DateTime.Now },
                        new Course { Title = "Physics", Description = "Introduction to Physics", Credits = 4, DateCreated = DateTime.Now },
                        new Course { Title = "Chemistry", Description = "Basic Chemistry Concepts", Credits = 3, DateCreated = DateTime.Now }
                    );
                }

                context.SaveChanges();
            }
        }
    }
}