using ApplicationLayer.DTO;
using ApplicationLayer.Helpers;
using ApplicationLayer.Services.Interfaces;
using AutoMapper;
using DomainLayer.Entities;
using Infrastructure.Repositories.Interfaces;

namespace ApplicationLayer.Services.Implementations

{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountDao;
        private readonly IMapper _mapper;

        public AccountService(IAccountRepository accountDao, IMapper mapper)
        {
            _accountDao = accountDao;
            _mapper = mapper;
        }

        public async Task<UserDTO?> FindUserByCredentials(string username, string password)
        {
            string passwordHash = SecurityHelper.ComputeSha256Hash(password);
            var user = await _accountDao.FindUserByCredentials(username, passwordHash);
            return user == null ? null : _mapper.Map<UserDTO>(user);
        }

        public async Task<UserDTO?> FindUserByUsernameAsync(string username)
        {
            var user = await _accountDao.FindUserByUsernameAsync(username);
            return user == null ? null : _mapper.Map<UserDTO>(user);
        }

        public async Task<UserDTO> RegisterUserAsync(UserDTO dto)
        {
            var newUser = _mapper.Map<User>(dto);
            // Only set password hash when a password is provided (normal signup).
            // For external logins (e.g., Google), dto.Password may be null/empty -> leave PasswordHash as null.
            if (!string.IsNullOrEmpty(dto.Password))
            {
                newUser.PasswordHash = SecurityHelper.ComputeSha256Hash(dto.Password);
            }
            else
            {
                newUser.PasswordHash = null;
            }
            newUser.IsActive = true;
            // respect RoleId from DTO when provided (admin can set dto.RoleId = 2), otherwise default to 1
            newUser.RoleId = dto.RoleId ?? 1;
            var created = await _accountDao.RegisterUserAsync(newUser);
            return _mapper.Map<UserDTO>(created);
        }

        public async Task<bool> IsUsernameTakenAsync(string username)
        {
            return await _accountDao.IsUsernameTakenAsync(username);
        }

        public async Task<bool> IsEmailTakenAsync(string email)
        {
            return await _accountDao.IsEmailTakenAsync(email);
        }

        public async Task<UserDTO?> FindUserByEmailAsync(string email)
        {
            var user = await _accountDao.FindUserByEmailAsync(email);
            return user == null ? null : _mapper.Map<UserDTO>(user);
        }

        public async Task AddExternalLoginAsync(ExternalLogin externalLogin)
        {
            await _accountDao.AddExternalLoginAsync(externalLogin);
        }

        public async Task<ExternalLogin?> FindUserByEmailExternalLogin(string email)
        {
            return await _accountDao.FindUserByEmailExternalLogin(email);
        }

        public async Task<UserDTO?> FindUserByIdAsync(int userId)
        {
            var user = await _accountDao.FindUserByIdAsync(userId);
            if (user == null) return null;
            return _mapper.Map<UserDTO>(user);
        }

        public async Task UpdateUserAsync(UserProfileUpdateDTO dto)
        {
            var user = await _accountDao.FindUserByIdAsync(dto.UserId);
            if (user == null)
            {
                throw new InvalidOperationException("User not found");
            }

            user.FullName = dto.FullName;
            user.Email = dto.Email;
            user.Phone = dto.Phone;
            user.Address = dto.Address;
            user.DateOfBirth = dto.DateOfBirth;
            user.AvatarUrl = dto.AvatarUrl;

            await _accountDao.UpdateUserAsync(user);
        }

        public async Task<bool> ChangePasswordAsync(ChangePasswordDTO dto)
        {
            var user = await _accountDao.FindUserByIdAsync(dto.UserId);
            if (user == null)
            {
                return false;
            }

            var currentHash = SecurityHelper.ComputeSha256Hash(dto.CurrentPassword);
            if (!string.Equals(user.PasswordHash, currentHash, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            user.PasswordHash = SecurityHelper.ComputeSha256Hash(dto.NewPassword);
            await _accountDao.UpdateUserAsync(user);
            return true;
        }

        public async Task<bool> SetPasswordAsync(SetPasswordDTO dto)
        {
            var user = await _accountDao.FindUserByIdAsync(dto.UserId);
            if (user == null)
            {
                return false;
            }

            // Set password for users who don't have one (Google login users)
            user.PasswordHash = SecurityHelper.ComputeSha256Hash(dto.NewPassword);
            await _accountDao.UpdateUserAsync(user);
            return true;
        }

        public async Task<bool> HasPasswordAsync(int userId)
        {
            var IsHasPassword = false;
            IsHasPassword = await _accountDao.HasPasswordAsync(userId);
            return IsHasPassword;
        }
    }
}