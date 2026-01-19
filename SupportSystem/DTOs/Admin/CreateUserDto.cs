
namespace SupportSystem.API.DTOs.Admin
{
    public class CreateUserDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; } // Admin, Agent, Customer
        public string Password { get; set; }
    }
}
