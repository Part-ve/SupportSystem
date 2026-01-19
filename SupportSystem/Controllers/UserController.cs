
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportSystem.API.Data;
using SupportSystem.API.DTOs.Admin;
using SupportSystem.API.Models;

namespace SupportSystem.API.Controllers
{
    [Route("api/admin/users")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _db;

        public UserController(AppDbContext db)
        {
            _db = db;
        }

        // GET: api/admin/users
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var users = _db.Users
                .Select(u => new
                {
                    u.Id,
                    u.FullName,
                    u.Email,
                    u.Role,
                    u.IsActive,
                    u.CreatedAt
                })
                .ToList();

            return Ok(users);
        }

        // GET: api/admin/users/5
        [HttpGet("{id:int}")]
        public IActionResult GetUser(int id)
        {
            var u = _db.Users.Find(id);
            if (u == null) return NotFound();

            return Ok(new
            {
                u.Id,
                u.FullName,
                u.Email,
                u.Role,
                u.IsActive,
                u.CreatedAt
            });
        }

        // POST: api/admin/users
        [HttpPost]
        public IActionResult CreateUser([FromBody] CreateUserDto dto)
        {
            if (_db.Users.Any(x => x.Email == dto.Email))
                return BadRequest("Email already exists.");

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Role = dto.Role,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                IsActive = true
            };

            _db.Users.Add(user);
            _db.SaveChanges();

            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, new
            {
                user.Id,
                user.FullName,
                user.Email,
                user.Role,
                user.IsActive
            });
        }

        // PUT: api/admin/users/5
        [HttpPut("{id:int}")]
        public IActionResult UpdateUser(int id, [FromBody] UpdateUserDto dto)
        {
            var user = _db.Users.Find(id);
            if (user == null) return NotFound();

            user.FullName = dto.FullName ?? user.FullName;
            user.Role = string.IsNullOrWhiteSpace(dto.Role) ? user.Role : dto.Role;
            user.IsActive = dto.IsActive;

            _db.SaveChanges();
            return Ok(new { message = "User updated." });
        }

        // PUT: api/admin/users/5/reset-password
        [HttpPut("{id:int}/reset-password")]
        public IActionResult ResetPassword(int id, [FromBody] string newPassword)
        {
            var user = _db.Users.Find(id);
            if (user == null) return NotFound();

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            _db.SaveChanges();

            return Ok(new { message = "Password reset." });
        }

        // DELETE: api/admin/users/5 (soft delete -> deactivate)
        [HttpDelete("{id:int}")]
        public IActionResult DeactivateUser(int id)
        {
            var user = _db.Users.Find(id);
            if (user == null) return NotFound();

            user.IsActive = false;
            _db.SaveChanges();

            return Ok(new { message = "User deactivated." });
        }

        // Optional hard delete (use carefully)
        [HttpDelete("{id:int}/hard")]
        public IActionResult HardDeleteUser(int id)
        {
            var user = _db.Users.Find(id);
            if (user == null) return NotFound();

            _db.Users.Remove(user);
            _db.SaveChanges();
            return Ok(new { message = "User deleted permanently." });
        }
    }
}
