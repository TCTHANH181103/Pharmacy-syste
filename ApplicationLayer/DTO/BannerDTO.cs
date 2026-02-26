using System.ComponentModel.DataAnnotations;

namespace ApplicationLayer.DTO;

public class BannerDTO
{
    public int BannerId { get; set; }

    [Required(ErrorMessage = "Tiêu đề không được để trống.")]
    [StringLength(255, ErrorMessage = "Tiêu đề tối đa 255 ký tự.")]
    public string Title { get; set; } = string.Empty;

    public string ImageUrl { get; set; } = string.Empty;

    [StringLength(500)]
    public string? RedirectUrl { get; set; }

    [StringLength(50, ErrorMessage = "Vị trí tối đa 50 ký tự.")]
    public string? Position { get; set; }

    public bool IsActive { get; set; } = true;

    [DataType(DataType.Date)]
    public DateTime? StartDate { get; set; }

    [DataType(DataType.Date)]
    public DateTime? EndDate { get; set; }

    public DateTime? CreatedAt { get; set; }
}
