
namespace SupportSystem.API.DTOs
{
    public class ChangePasswordDto
    {
        public string CurrentPassword { get; set; } // optional for admin
        public string NewPassword { get; set; }
    }
}
