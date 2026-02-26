using System.ComponentModel.DataAnnotations;

namespace PharmacyProject.Models.ViewModels
{
    public class ForceChangePasswordViewModel
    {
        [Required]
        public int UserId { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }

        [Required(ErrorMessage = "Mật khẩu mới là bắt buộc")]
        [MinLength(6, ErrorMessage = "Mật khẩu mới phải từ 6 ký tự trở lên")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\W)[^\s]+$",
        ErrorMessage = "Mật khẩu phải có ít nhất 1 chữ thường, 1 chữ in hoa, 1 ký tự đặc biệt và không chứa khoảng trắng")]
        public string? NewPassword { get; set; }

        [Required(ErrorMessage = "Xác nhận mật khẩu là bắt buộc")]
        [Compare("NewPassword", ErrorMessage = "Mật khẩu xác nhận không khớp")]
        public string? ConfirmPassword { get; set; }
    }
}
