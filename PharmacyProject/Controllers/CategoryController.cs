using ApplicationLayer.DTO;
using ApplicationLayer.Services.Implementations;
using ApplicationLayer.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace PharmacyProject.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryService _service;
        private readonly IProductService _productService;
        private readonly ILogger<CategoryController> _logger;

        public CategoryController(ICategoryService service, IProductService productService, ILogger<CategoryController> logger)
        {
            _service = service;
            _productService = productService;
            _logger = logger;
        }

        // GET: Category
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> Index(string? q, string? sort = "date_desc")
        {
            try
            {
                var categories = await _service.GetAllAsync();

                // Filter by search keyword (CategoryName contains)
                if (!string.IsNullOrWhiteSpace(q))
                {
                    var keyword = q.Trim();
                    categories = categories.Where(c => (c.CategoryName ?? string.Empty).Contains(keyword, StringComparison.OrdinalIgnoreCase));
                }

                // Sort options
                // date_desc/date_asc use CategoryId as a proxy for created date (ID increase over time)
                categories = (sort ?? "date_desc") switch
                {
                    "alpha_asc" => categories.OrderBy(c => c.CategoryName, StringComparer.OrdinalIgnoreCase),
                    "alpha_desc" => categories.OrderByDescending(c => c.CategoryName, StringComparer.OrdinalIgnoreCase),
                    "date_asc" => categories.OrderBy(c => c.CategoryId),
                    _ => categories.OrderByDescending(c => c.CategoryId)
                };

                ViewBag.Q = q;
                ViewBag.Sort = sort;
                return View(categories.ToList());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Load categories failed");
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi tải danh sách danh mục.";
                return View(Array.Empty<CategoryDTO>());
            }
        }

        // GET: Category/Details/5
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> Details(int? id, int page = 1, int pageSize = 10)
        {
            if (id == null) return NotFound();

            var category = await _service.GetByIdAsync(id.Value);
            if (category == null) return NotFound();

            // Lấy sản phẩm theo danh mục (có TotalItems)
            var paged = await _productService.GetProductsPagedByCategoryAsync(id.Value, page, pageSize);

            ViewBag.Products = paged.Items;       // IEnumerable<ProductDTO>
            ViewBag.TotalProducts = paged.TotalItems;  // dùng hiển thị badge
            ViewBag.Page = paged.PageNumber;
            ViewBag.PageSize = paged.PageSize;
            ViewBag.TotalPages = paged.TotalPages;

            return View(category);  // View dùng CategoryDTO như đã sửa
        }


        // GET: Category/Create
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> Create()
        {
            try
            {
                await LoadParentsDropDownAsync();
                return View(new CategoryDTO());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Load parent categories for create failed");
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi tải danh mục cha.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Category/Create
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> Create(CategoryDTO dto)
        {
            if (!ModelState.IsValid)
            {
                await LoadParentsDropDownAsync(dto.ParentCategoryId);
                return View(dto);
            }

            try
            {
                await _service.CreateAsync(dto);
                TempData["SuccessMessage"] = "Tạo danh mục thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Create category failed");
                ModelState.AddModelError(string.Empty, "Có lỗi xảy ra khi tạo danh mục.");
            }

            await LoadParentsDropDownAsync(dto.ParentCategoryId);
            return View(dto);
        }

        // GET: Category/Edit/5
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null) return NotFound();

            try
            {
                var dto = await _service.GetByIdAsync(id.Value);
                if (dto is null) return NotFound();

                await LoadParentsDropDownAsync(dto.ParentCategoryId);
                return View(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Load category for edit failed, id={Id}", id);
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi tải danh mục để chỉnh sửa.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Category/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> Edit(int id, CategoryDTO dto)
        {
            if (id != dto.CategoryId) return NotFound();

            if (!ModelState.IsValid)
            {
                await LoadParentsDropDownAsync(dto.ParentCategoryId);
                return View(dto);
            }

            try
            {
                await _service.UpdateAsync(dto);
                TempData["SuccessMessage"] = "Cập nhật danh mục thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Update category failed, id={Id}", id);
                ModelState.AddModelError(string.Empty, "Có lỗi xảy ra khi cập nhật danh mục.");
            }

            await LoadParentsDropDownAsync(dto.ParentCategoryId);
            return View(dto);
        }

        // GET: Category/Delete/5
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> Delete(int? id, int page = 1, int pageSize = 10)
        {
            if (id == null) return NotFound();

            var category = await _service.GetByIdAsync(id.Value);
            if (category == null) return NotFound();

            var paged = await _productService.GetProductsPagedByCategoryAsync(id.Value, page, pageSize);
            ViewBag.Products = paged.Items;
            ViewBag.TotalProducts = paged.TotalItems;
            ViewBag.Page = paged.PageNumber;
            ViewBag.PageSize = paged.PageSize;
            ViewBag.TotalPages = paged.TotalPages;

            return View(category);
        }


        // POST: Category/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var ok = await _service.DeleteAsync(id);
                TempData[ok ? "SuccessMessage" : "ErrorMessage"] =
                    ok ? "Xóa danh mục thành công."
                       : "Không thể xóa danh mục. Có thể đang được sử dụng hoặc có danh mục con.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Delete category failed, id={Id}", id);
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi xóa danh mục.";
            }
            return RedirectToAction(nameof(Index));
        }

        // Helpers
        private async Task LoadParentsDropDownAsync(int? selectedId = null)
        {
            var parents = await _service.GetParentsAsync();
            ViewBag.ParentCategoryId = new SelectList(parents, "CategoryId", "CategoryName", selectedId);
        }
    }
}



