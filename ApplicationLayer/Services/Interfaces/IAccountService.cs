using ApplicationLayer.DTO;
using DomainLayer.Entities;


namespace ApplicationLayer.Services.Interfaces

{
    public interface IAccountService
    {
        Task<UserDTO?> FindUserByCredentials(string username, string password);
        Task<UserDTO?> FindUserByUsernameAsync(string username);
        Task<UserDTO> RegisterUserAsync(UserDTO dto);
        Task<bool> IsUsernameTakenAsync(string username);
        Task<bool> IsEmailTakenAsync(string email);
        Task<UserDTO?> FindUserByEmailAsync(string email);
        Task AddExternalLoginAsync(ExternalLogin externalLogin);
        Task<ExternalLogin?> FindUserByEmailExternalLogin(string email);
        Task<UserDTO?> FindUserByIdAsync(int userId);
        Task UpdateUserAsync(UserProfileUpdateDTO dto);
        Task<bool> ChangePasswordAsync(ChangePasswordDTO dto);
        Task<bool> SetPasswordAsync(SetPasswordDTO dto);
        Task<bool> HasPasswordAsync(int userId);
    }
}
