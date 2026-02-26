using ApplicationLayer.DTO;
using ApplicationLayer.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PharmacyProject.Controllers;

public class BannerController : Controller
{
    private readonly IBannerService _service;
    private readonly IImageService _imageService;

    public BannerController(IBannerService service, IImageService imageService)
    {
        _service = service;
        _imageService = imageService;
    }

    // GET: Banner
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Index()
    {
        var banners = await _service.GetAllAsync();
        return View(banners.OrderByDescending(b => b.CreatedAt));
    }

    // GET: Banner/Details/5
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Details(int id)
    {
        var banner = await _service.GetByIdAsync(id);
        if (banner is null)
        {
            return NotFound();
        }

        await PopulatePositionsSelectAsync(banner.Position);
        return View(banner);
    }

    // GET: Banner/Create
    [Authorize(Policy = "AdminOnly")]
    public IActionResult Create()
    {
        return View(new BannerDTO { IsActive = true, StartDate = DateTime.Today });
    }

    // POST: Banner/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create(BannerDTO dto, IFormFile? imageFile)
    {
        if (imageFile is null || imageFile.Length == 0)
        {
            ModelState.AddModelError("ImageUrl", "Vui lòng chọn ảnh banner.");
        }

        // RedirectUrl is optional; no file upload anymore

        if (!ModelState.IsValid)
        {
            await PopulatePositionsSelectAsync(dto.Position);
            return View(dto);
        }

        try
        {
            if (imageFile != null)
            {
                await using var stream = imageFile.OpenReadStream();
                dto.ImageUrl = await _imageService.UploadImageAsync(stream, imageFile.FileName, imageFile.ContentType, "banners");
            }

            // No redirect file upload

            await _service.CreateAsync(dto);
            TempData["SuccessMessage"] = "Tạo banner thành công.";
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }
        catch (Exception)
        {
            ModelState.AddModelError(string.Empty, "Có lỗi xảy ra khi tạo banner.");
        }

        await PopulatePositionsSelectAsync(dto.Position);
        return View(dto);
    }

    // GET: Banner/Edit/5
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Edit(int id)
    {
        var banner = await _service.GetByIdAsync(id);
        if (banner is null)
        {
            return NotFound();
        }

        await PopulatePositionsSelectAsync(banner.Position);
        return View(banner);
    }

    // POST: Banner/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Edit(int id, BannerDTO dto, IFormFile? imageFile)
    {
        if (id != dto.BannerId)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await PopulatePositionsSelectAsync(dto.Position);
            return View(dto);
        }

        try
        {
            var existing = await _service.GetByIdAsync(id);

            if (imageFile != null && imageFile.Length > 0)
            {
                await using var stream = imageFile.OpenReadStream();
                dto.ImageUrl = await _imageService.UploadImageAsync(stream, imageFile.FileName, imageFile.ContentType, "banners");
            }
            else
            {
                dto.ImageUrl = existing?.ImageUrl ?? dto.ImageUrl;
            }

            if (string.IsNullOrWhiteSpace(dto.RedirectUrl))
            {
                dto.RedirectUrl = existing?.RedirectUrl;
            }

            await _service.UpdateAsync(dto);
            TempData["SuccessMessage"] = "Cập nhật banner thành công.";
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, $"Có lỗi xảy ra khi cập nhật banner: {ex.Message}");
        }

        await PopulatePositionsSelectAsync(dto.Position);
        return View(dto);
    }

    // GET: Banner/Delete/5
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(int id)
    {
        var banner = await _service.GetByIdAsync(id);
        if (banner is null)
        {
            return NotFound();
        }

        return View(banner);
    }

    // POST: Banner/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        TempData[deleted ? "SuccessMessage" : "ErrorMessage"] = deleted
            ? "Xóa banner thành công."
            : "Không tìm thấy banner để xóa.";

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulatePositionsSelectAsync(string? selected = null)
    {
        var options = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "hero:1", "hero:2", "hero:3",
            "feature:1", "feature:2", "feature:3",
            "grid:1", "grid:2", "grid:3", "grid:4"
        };

        foreach (var pos in await _service.GetAllAsync())
        {
            if (!string.IsNullOrWhiteSpace(pos.Position))
            {
                options.Add(pos.Position.Trim());
            }
        }

        var selectItems = options
            .Select(value => new SelectListItem
            {
                Value = value,
                Text = DescribePosition(value),
                Selected = !string.IsNullOrWhiteSpace(selected) && value.Equals(selected, StringComparison.OrdinalIgnoreCase)
            })
            .OrderBy(item => item.Value)
            .ToList();

        selectItems.Insert(0, new SelectListItem
        {
            Value = string.Empty,
            Text = "-- Chọn vị trí --",
            Selected = string.IsNullOrWhiteSpace(selected)
        });

        ViewBag.PositionOptions = selectItems;
    }

    private static string DescribePosition(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return value;

        var parts = value.Split(':', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var zone = parts.Length > 0 ? parts[0].ToLowerInvariant() : "hero";
        var order = parts.Length > 1 ? parts[1] : "";

        string OrderAlias(string ord)
        {
            if (int.TryParse(ord, out var n))
            {
                return n switch
                {
                    1 => "Đầu",
                    2 => "Giữa",
                    3 => "Cuối",
                    _ => "#" + n
                };
            }
            return string.IsNullOrWhiteSpace(ord) ? string.Empty : ord;
        }

        var alias = OrderAlias(order);

        return zone switch
        {
            "hero" => $"Slider chính - {alias} ({value})",
            "feature" => $"Banner nổi bật - {alias} ({value})",
            "grid" => $"Banner lưới - {alias} ({value})",
            _ => value
        };
    }

    private static string FormatOrder(string order)
    {
        if (int.TryParse(order, out var number))
        {
            return "#" + number;
        }
        return string.IsNullOrWhiteSpace(order) ? string.Empty : order;
    }
}
