using DomainLayer.Entities;
using Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.Implementations
{
    public class AccountRepository : GenericRepository<User>, IAccountRepository
    {
        public AccountRepository(PharmacyStoreDbContext context) : base(context)
        {
        }

        public async Task<User?> FindUserByCredentials(string username, string passwordHash)
        {
            return await _context.Users
                .Include(u => u.Role).FirstOrDefaultAsync(u => u.Username == username && u.PasswordHash == passwordHash && u.IsActive == true);
        }

        public async Task<User?> FindUserByUsernameAsync(string username)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Username == username && u.IsActive == true);
        }

        public async Task<bool> IsUsernameTakenAsync(string username)
        {
            return await _dbSet.AnyAsync(u => u.Username == username);
        }

        public async Task<bool> IsEmailTakenAsync(string email)
        {
            return await _dbSet.AnyAsync(u => u.Email == email);
        }

        public async Task<User> RegisterUserAsync(User newUser)
        {
            return await AddAsync(newUser);
        }

        public async Task<User?> FindUserByEmailAsync(string email)
        {
            return await _context.Users
                .Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task AddExternalLoginAsync(ExternalLogin externalLogin)
        {
            _context.ExternalLogins.Add(externalLogin);
            await _context.SaveChangesAsync();
        }

        public async Task<ExternalLogin?> FindUserByEmailExternalLogin(string email)
        {
            return await _context.ExternalLogins.FirstOrDefaultAsync(e => e.Email == email);
        }

        public async Task<User?> FindUserByIdAsync(int userId)
        {
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == userId && u.IsActive == true);
        }

        public async Task UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> HasPasswordAsync(int userId)
        {
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == userId);
            return user != null && !string.IsNullOrEmpty(user.PasswordHash);
        }
    }
}
