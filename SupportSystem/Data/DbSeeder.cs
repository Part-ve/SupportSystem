
using BCrypt.Net;
using SupportSystem.API.Data;
using SupportSystem.API.Models;

namespace SupportSystem.API.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext db)
        {
            if (!db.Users.Any(u => u.Role == "Admin"))
            {
                var admin = new User
                {
                    FullName = "System Admin",
                    Email = "admin@support.local",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Role = "Admin",
                    IsActive = true
                };
                db.Users.Add(admin);
                db.SaveChanges();
            }
        }
    }
}
