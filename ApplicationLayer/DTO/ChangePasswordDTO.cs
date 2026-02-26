using System.ComponentModel.DataAnnotations;

namespace ApplicationLayer.DTO
{
    public class ChangePasswordDTO
    {
        public int UserId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu hiện tại")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới")]
        [MinLength(6, ErrorMessage = "Mật khẩu phải từ 6 ký tự trở lên")]
        [RegularExpression("^(?=.*[a-z])(?=.*[A-Z])(?=.*\\W)[^\\s]+$", ErrorMessage = "Mật khẩu phải có ít nhất 1 chữ thường, 1 chữ in hoa, 1 ký tự đặc biệt và không chứa khoảng trắng")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu mới")]
        [Compare("NewPassword", ErrorMessage = "Mật khẩu xác nhận không khớp")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}










