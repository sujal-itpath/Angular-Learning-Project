using Microsoft.EntityFrameworkCore;
using Task_Management.Constants;
using Task_Management.EntityModel;

namespace Task_Management.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext context)
        {
            // Apply pending migrations automatically
            context.Database.Migrate();

            // ✅ Seed Admin User if not exists
            if (!context.Users.Any(u => u.Email == "admin@gmail.com" && u.Password == "Admin@123"))
            {
                var admin = new UserEntity
                {
                    Email = "admin@gmail.com",
                    Name = "Admin",
                    Password = "Admin@123",
                    Role = UserRole.Admin,
                    IsActive = true,
                    IsDelete = false
                };

                context.Users.Add(admin);
                context.SaveChanges();
            }

            // ✅ Seed StatusEntity if not exists
            var statuses = new List<string> { "New", "Start", "OnHold", "InProgress", "Stop", "Completed" };

            foreach (var statusName in statuses)
            {
                if (!context.Statuses.Any(s => s.Name == statusName))
                {
                    context.Statuses.Add(new StatusEntity
                    {
                        Name = statusName
                    });
                }
            }

            context.SaveChanges();
        }
    }
}
