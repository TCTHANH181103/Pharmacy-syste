using System;
using System.ComponentModel.DataAnnotations;

namespace ApplicationLayer.DTO
{
    public class UserProfileUpdateDTO
    {
        public int UserId { get; set; }

        [Required(ErrorMessage = "Họ và tên là bắt buộc")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Họ và tên phải từ 2-50 ký tự")]
        public string? FullName { get; set; }

        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        [StringLength(100, ErrorMessage = "Email tối đa 100 ký tự")]
        public string? Email { get; set; }

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [StringLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự")]
        public string? Phone { get; set; }

        [StringLength(200, ErrorMessage = "Địa chỉ tối đa 200 ký tự")]
        public string? Address { get; set; }

        [DataType(DataType.Date)]
        public DateOnly? DateOfBirth { get; set; }

        [StringLength(500, ErrorMessage = "Link ảnh không vượt quá 500 ký tự")]
        public string? AvatarUrl { get; set; }
    }
}

