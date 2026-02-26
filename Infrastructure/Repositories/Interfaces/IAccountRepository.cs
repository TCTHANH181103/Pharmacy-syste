using DomainLayer.Entities;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.Interfaces
{
    public interface IAccountRepository : IGenericRepository<User>
    {
        Task<User?> FindUserByCredentials(string username, string passwordHash);
        Task<User?> FindUserByUsernameAsync(string username);
        Task<User> RegisterUserAsync(User newUser);
        Task<bool> IsUsernameTakenAsync(string username);
        Task<bool> IsEmailTakenAsync(string email);
        Task<User?> FindUserByEmailAsync(string email);
        Task AddExternalLoginAsync(ExternalLogin externalLogin);
        Task<ExternalLogin?> FindUserByEmailExternalLogin(string email);
        Task<User?> FindUserByIdAsync(int userId);
        Task UpdateUserAsync(User user);
        Task<bool> HasPasswordAsync(int userId);
    }
}
