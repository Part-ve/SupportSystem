
namespace SupportSystem.API.DTOs.Admin
{
    public class UpdateUserDto
    {
        public string FullName { get; set; }
        public string Role { get; set; } // Admin, Agent, Customer
        public bool IsActive { get; set; }
    }
}
