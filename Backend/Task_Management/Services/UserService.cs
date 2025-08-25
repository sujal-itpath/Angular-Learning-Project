using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Task_Management.EntityModel;
using Task_Management.Repository;
using Task_Management.Constants;

namespace Task_Management.Services
{
    
    public class UserService : IUserService
    {
        private readonly IGenericRepository<UserEntity> _userRepo;
        private readonly IConfiguration _config;

        public UserService(IGenericRepository<UserEntity> userRepo, IConfiguration config)
        {
            _userRepo = userRepo;
            _config = config;
        }

        // ✅ User login by email + password
        public async Task<string?> LoginAsync(string email, string password)
        {
            try
            {
                var user = (await _userRepo.GetAllAsync())
                           .FirstOrDefault(u => u.Email == email
                                             && u.Password == password
                                             && u.IsActive
                                             && !u.IsDelete);

                if (user == null)
                    return null; // handled by controller as Unauthorized

                return GenerateJwtToken(user);
            }
            catch (Exception ex)
            {
                throw new Exception($"Login failed: {ex.Message}");
            }
        }

        // ✅ Admin-only create user
        public async Task<string> CreateUserAsync(UserEntity user, UserEntity adminUser)
        {
            try
            {
                if (adminUser.Role != UserRole.Admin)
                    return "Unauthorized: Only Admin can create users";

                // Check unique email
                var existingUser = (await _userRepo.GetAllAsync())
                                   .FirstOrDefault(u => u.Email == user.Email && !u.IsDelete);
                if (existingUser != null)
                    return "Email already exists";

                await _userRepo.AddAsync(user);
                await _userRepo.SaveChangesAsync();
                return "User created successfully";
            }
            catch (Exception ex)
            {
                return $"Failed to create user: {ex.Message}";
            }
        }

        // ✅ Admin-only edit user
        public async Task<string> EditUserAsync(UserEntity updatedUser, UserEntity adminUser)
        {
            try
            {
                if (adminUser.Role != UserRole.Admin)
                    return "Unauthorized: Only Admin can edit users";

                var user = await _userRepo.GetByIdAsync(updatedUser.Id);
                if (user == null || user.IsDelete)
                    return "User not found or deleted";

                // Update allowed fields
                user.Name = updatedUser.Name;
                user.Email = updatedUser.Email;
                user.Role = updatedUser.Role;
                user.IsActive = updatedUser.IsActive;

                _userRepo.Update(user);
                await _userRepo.SaveChangesAsync();

                return "User updated successfully";
            }
            catch (Exception ex)
            {
                return $"Failed to update user: {ex.Message}";
            }
        }

        // ✅ Admin-only delete user
        public async Task<string> DeleteUserAsync(int userId, UserEntity adminUser)
        {
            try
            {
                if (adminUser.Role != UserRole.Admin)
                    return "Unauthorized: Only Admin can delete users";

                var user = await _userRepo.GetByIdAsync(userId);
                if (user == null)
                    return "User not found";

                user.IsDelete = true;
                _userRepo.Update(user);
                await _userRepo.SaveChangesAsync();

                return "User deleted successfully";
            }
            catch (Exception ex)
            {
                return $"Failed to delete user: {ex.Message}";
            }
        }

        // ✅ Admin-only get all users
        public async Task<IEnumerable<UserEntity>> GetAllUsersAsync(UserEntity adminUser)
        {
            try
            {
                if (adminUser.Role != UserRole.Admin)
                    return Enumerable.Empty<UserEntity>();

                var users = await _userRepo.GetAllAsync();
                return users.Where(u => !u.IsDelete);
            }
            catch
            {
                return Enumerable.Empty<UserEntity>();
            }
        }

        // ✅ JWT Token generator
        private string GenerateJwtToken(UserEntity user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}