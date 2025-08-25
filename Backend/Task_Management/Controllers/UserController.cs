using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Task_Management.Dtos;
using Task_Management.EntityModel;
using Task_Management.Services;
using Task_Management.Constants;

namespace Task_Management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // LOGIN (for all users)
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                var token = await _userService.LoginAsync(dto.Email, dto.Password);

                if (string.IsNullOrWhiteSpace(token))
                {
                    return Unauthorized(new { message = "Invalid credentials or inactive/deleted user" });
                }

                return Ok(new { token });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Login error", error = ex.Message });
            }
        }

        // CREATE USER (Only Admin)
        [HttpPost("create")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
        {
            try
            {
                var adminUser = GetLoggedInUser();

                var newUser = new UserEntity
                {
                    Email = dto.Email,
                    Password = dto.Password, 
                    Name = dto.Name,
                    Role = dto.Role,
                    IsActive = true,
                    IsDelete = false
                };

                var result = await _userService.CreateUserAsync(newUser, adminUser);

                if (result.StartsWith("Unauthorized"))
                    return Forbid();

                if (result.StartsWith("Failed") || result.StartsWith("Email"))
                    return BadRequest(new { message = result });

                return Ok(new { message = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Create user error", error = ex.Message });
            }
        }

        // EDIT USER (Only Admin)
        [HttpPut("edit/{id}")]
        [Authorize(Roles = "Admin")]    
        public async Task<IActionResult> EditUser(int id, [FromBody] CreateUserDto dto)
        {
            try
            {
                var adminUser = GetLoggedInUser();

                var updatedUser = new UserEntity
                {
                    Name = dto.Name,
                    Id = id,
                    Email = dto.Email,
                    Password = dto.Password,
                    Role = dto.Role,
                    IsActive = true,
                    IsDelete = false
                };

                var result = await _userService.EditUserAsync(updatedUser, adminUser);

                if (result.StartsWith("Unauthorized"))
                    return Forbid();

                if (result.Contains("not found"))
                    return NotFound(new { message = result });

                if (result.StartsWith("Failed"))
                    return BadRequest(new { message = result });

                return Ok(new { message = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Edit user error", error = ex.Message });
            }
        }

        // DELETE USER (Only Admin)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                var adminUser = GetLoggedInUser();

                var result = await _userService.DeleteUserAsync(id, adminUser);

                if (result.StartsWith("Unauthorized"))
                    return Forbid();

                if (result.Contains("not found"))
                    return NotFound(new { message = result });

                if (result.StartsWith("Failed"))
                    return BadRequest(new { message = result });

                return Ok(new { message = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Delete user error", error = ex.Message });
            }
        }

        // GET ALL USERS (Only Admin)
        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var adminUser = GetLoggedInUser();

                var users = await _userService.GetAllUsersAsync(adminUser);

                if (users == null || !users.Any())
                    return Ok(new { message = "No users found or unauthorized" });

                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Get users error", error = ex.Message });
            }
        }

        // Helper: extract logged-in user info from JWT
        private UserEntity GetLoggedInUser()
        {
            var claimsIdentity = User.Identity as ClaimsIdentity;
            if (claimsIdentity == null) return null;

            var idClaim = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var emailClaim = claimsIdentity.FindFirst(ClaimTypes.Email)?.Value;
            var roleClaim = claimsIdentity.FindFirst(ClaimTypes.Role)?.Value;

            return new UserEntity
            {
                Id = idClaim != null ? int.Parse(idClaim) : 0,
                Email = emailClaim,
                Role = Enum.TryParse<UserRole>(roleClaim, out var role) ? role : UserRole.User
            };
        }
    }
}
