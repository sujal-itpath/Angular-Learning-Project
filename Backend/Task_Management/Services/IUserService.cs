using Task_Management.EntityModel;

namespace Task_Management.Services
{
    public interface IUserService
    {
        Task<string?> LoginAsync(string email, string password);
        Task<string> CreateUserAsync(UserEntity user, UserEntity adminUser);
        Task<string> EditUserAsync(UserEntity updatedUser, UserEntity adminUser);
        Task<string> DeleteUserAsync(int userId, UserEntity adminUser);
        Task<IEnumerable<UserEntity>> GetAllUsersAsync(UserEntity adminUser);
    }
}
