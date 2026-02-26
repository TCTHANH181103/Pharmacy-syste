using ApplicationLayer.DTO;
using Microsoft.AspNetCore.Http;

namespace PharmacyProject.Models.ViewModels
{
    public class ProfileEditViewModel : UserProfileUpdateDTO
    {
        public string? Username { get; set; }
        public IFormFile? AvatarFile { get; set; }

        public ProfileEditViewModel()
        {
        }
    }
}










