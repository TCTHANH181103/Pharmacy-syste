using System;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace ApplicationLayer.DTO
{
    public class UserDTO
    {
        public int? UserId { get; set; }
        
        [StringLength(30, MinimumLength = 4, ErrorMessage = "Tên đăng nhập phải từ 4-30 ký tự")]
        [RegularExpression(@"^\S+$", ErrorMessage = "Tên đăng nhập không được chứa khoảng trắng")]
        public string? Username { get; set; }

        [StringLength(50, MinimumLength = 2, ErrorMessage = "Họ và tên phải từ 2-50 ký tự")]
        [RegularExpression(@"^\S+(?:\s+\S+)*$", ErrorMessage = "Họ và tên không được có khoảng trắng ở đầu/cuối hoặc nhiều khoảng trắng liên tiếp")]
        public string? FullName { get; set; }

        [RegularExpression(@"^\d{10}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và không chứa khoảng trắng")]
        public string? Phone { get; set; }

        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        [StringLength(100, ErrorMessage = "Email tối đa 100 ký tự")]
        public string? Email { get; set; }

        [StringLength(200, ErrorMessage = "Địa chỉ tối đa 200 ký tự")]
        public string? Address { get; set; }
        [DataType(DataType.Date)]
        public DateOnly? DateOfBirth { get; set; }

        [StringLength(500)]
        public string? AvatarUrl { get; set; }

        [MinLength(6, ErrorMessage = "Mật khẩu phải từ 6 ký tự trở lên")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\W)[^\s]+$",
        ErrorMessage = "Mật khẩu phải có ít nhất 1 chữ thường, 1 chữ in hoa, 1 ký tự đặc biệt và không chứa khoảng trắng")]
        public string? Password { get; set; }

        [Compare("Password", ErrorMessage = "Mật khẩu xác nhận không khớp")]
        [RegularExpression(@"^\S+$", ErrorMessage = "Xác nhận mật khẩu không được chứa khoảng trắng")]
        public string? ConfirmPassword { get; set; }
        public bool? IsActive { get; set; }
        public string? RoleName { get; set; }
        public int? RoleId { get; set; }
    }
}

