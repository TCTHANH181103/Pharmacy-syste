using ApplicationLayer.DTO;
using ApplicationLayer.Helpers;
using ApplicationLayer.Services.Interfaces;
using DomainLayer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using static System.Net.Mime.MediaTypeNames;


namespace PharmacyProject.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly IImageService _imageService;

        public ProductController(IProductService productService, IImageService imageService)
        {
            _productService = productService;
            _imageService = imageService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Search(string? q, int page = 1, int size = 20)
        {
            if (string.IsNullOrWhiteSpace(q))
            {
                return RedirectToAction(nameof(Store));
            }

            var allProducts = await _productService.GetAllProductsAsync();
            var keyword = q.Trim();
            
            var filtered = allProducts
                .Where(p => StringHelper.ContainsIgnoreDiacritics(p.ProductName ?? string.Empty, keyword) ||
                           StringHelper.ContainsIgnoreDiacritics(p.Description ?? string.Empty, keyword))
                .ToList();

            var totalItems = filtered.Count;
            var pagedItems = filtered
                .Skip((page - 1) * size)
                .Take(size)
                .ToList();

            var paged = new PagedResult<ProductDTO>
            {
                Items = pagedItems,
                TotalItems = totalItems,
                PageNumber = page,
                PageSize = size
            };

            ViewBag.SearchQuery = q;
            return View("Store", paged);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Store(int page = 1, int size = 20, int? categoryId = null)
        {
            PagedResult<ProductDTO> paged =
                categoryId.HasValue
                ? await _productService.GetProductsPagedByCategoryAsync(categoryId.Value, page, size)
                : await _productService.GetProductsPagedAsync(page, size);

            ViewBag.CategoryId = categoryId;
            return View(paged); 
        }

        // Load thêm 20 cái nữa (trả về HTML để append)
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> LoadMore(int page, int size = 20, int? categoryId = null)
        {
            var paged = categoryId.HasValue
                ? await _productService.GetProductsPagedByCategoryAsync(categoryId.Value, page, size)
                : await _productService.GetProductsPagedAsync(page, size);

            return PartialView("_Cards", paged.Items); // Views/Product/_Cards.cshtml
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Info(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound();

            // Lấy sản phẩm liên quan theo Category (loại trừ chính nó)
            var relatedPaged = await _productService.GetProductsPagedByCategoryAsync(product.CategoryId, page: 1, pageSize: 12);
            var related = relatedPaged.Items
                                      .Where(x => x.ProductId != id)
                                      .Take(10)
                                      .ToList();

            var vm = new ProductDetailsVM { Product = product, Related = related };
            return View(vm); // Views/Product/Info.cshtml
        }

        // GET: Product Staff
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> Index(string? q, string? sort = "date_desc", int page = 1, int pageSize = 10)
        {
            var products = await _productService.GetAllProductsAsync();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var keyword = q.Trim();
                products = products
                    .Where(p => (p.ProductName ?? string.Empty).Contains(keyword, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            products = (sort ?? "date_desc") switch
            {
                "alpha_asc" => products.OrderBy(p => p.ProductName, StringComparer.OrdinalIgnoreCase).ToList(),
                "alpha_desc" => products.OrderByDescending(p => p.ProductName, StringComparer.OrdinalIgnoreCase).ToList(),
                "date_asc" => products.OrderBy(p => p.ProductId).ToList(),
                _ => products.OrderByDescending(p => p.ProductId).ToList()
            };

            var totalItems = products.Count;
            page = Math.Max(1, page);
            pageSize = pageSize <= 0 ? 10 : pageSize;

            var pagedItems = products
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var model = new PagedResult<ProductDTO>
            {
                Items = pagedItems,
                TotalItems = totalItems,
                PageNumber = page,
                PageSize = pageSize
            };

            ViewBag.Q = q;
            ViewBag.Sort = sort;
            ViewBag.PageSize = pageSize;

            return View(model);
        }

        // GET: Product/Details/5
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var product = await _productService.GetProductByIdAsync(id.Value);
            if (product == null) return NotFound();

            return View(product); // View nhận ProductDTO
        }

        // GET: Product/Create
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> Create()
        {
            await PopulateCategoriesDropDownList();
            return View(new ProductDTO());
        }

        // POST: Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> Create(ProductDTO dto, IFormFile? mainImage, List<IFormFile>? additionalImages)
        {
            if (!ModelState.IsValid)
            {
                await PopulateCategoriesDropDownList(dto.CategoryId);
                return View(dto);
            }

            try
            {
                var created = await _productService.CreateProductAsync(dto);

                // Ảnh chính
                if (mainImage != null)
                {
                    using var stream = mainImage.OpenReadStream();
                    var imageUrl = await _imageService.UploadImageAsync(stream, mainImage.FileName, mainImage.ContentType);
                    await _imageService.CreateImageAsync(created.ProductId, imageUrl, true);
                }

                // Ảnh phụ
                if (additionalImages != null && additionalImages.Any())
                {
                    foreach (var image in additionalImages.Where(img => img != null && img.Length > 0))
                    {
                        using var stream = image.OpenReadStream();
                        var imageUrl = await _imageService.UploadImageAsync(stream, image.FileName, image.ContentType);
                        await _imageService.CreateImageAsync(created.ProductId, imageUrl, false);
                    }
                }

                TempData["SuccessMessage"] = "Thêm sản phẩm thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Lỗi khi tạo sản phẩm: {ex.Message}");
                await PopulateCategoriesDropDownList(dto.CategoryId);
                return View(dto);
            }
        }

        // GET: Product/Edit/5
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var dto = await _productService.GetProductByIdAsync(id.Value);
            if (dto == null) return NotFound();

            await PopulateCategoriesDropDownList(dto.CategoryId);
            return View(dto);
        }

        // POST: Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> Edit(int id, ProductDTO dto)
        {
            if (id != dto.ProductId) return NotFound();

            if (!ModelState.IsValid)
            {
                await PopulateCategoriesDropDownList(dto.CategoryId);
                return View(dto);
            }

            try
            {
                await _productService.UpdateProductAsync(dto);
                TempData["SuccessMessage"] = "Cập nhật sản phẩm thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                // optional: kiểm tra tồn tại
                var exists = await _productService.GetProductByIdAsync(id);
                if (exists == null) return NotFound();
                throw;
            }
        }

        // GET: Product/Delete/5
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var dto = await _productService.GetProductByIdAsync(id.Value);
            if (dto == null) return NotFound();
            return View(dto);
        }

        // POST: Product/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ok = await _productService.DeleteProductAsync(id);
            TempData[ok ? "SuccessMessage" : "ErrorMessage"] =
                ok ? "Xóa sản phẩm thành công!" : "Không thể xóa sản phẩm!";
            return RedirectToAction(nameof(Index));
        }

        // Ảnh
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> AddImage(int productId, IFormFile image, bool isMain = false)
        {
            try
            {
                if (image == null || image.Length == 0)
                    return Json(new { success = false, message = "Vui lòng chọn file ảnh" });

                using var stream = image.OpenReadStream();
                var imageUrl = await _imageService.UploadImageAsync(stream, image.FileName, image.ContentType);
                await _imageService.CreateImageAsync(productId, imageUrl, isMain);

                return Json(new { success = true, message = "Thêm ảnh thành công", imageUrl });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> DeleteImage(int imageId)
        {
            try
            {
                var result = await _imageService.DeleteImageAsync(imageId);
                return Json(new { success = result, message = result ? "Xóa ảnh thành công" : "Không thể xóa ảnh" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> SetMainImage(int productId, int imageId)
        {
            try
            {
                var result = await _imageService.SetMainImageAsync(productId, imageId);
                return Json(new { success = result, message = result ? "Đặt ảnh chính thành công" : "Không thể đặt ảnh chính" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> GetImages(int productId)
        {
            try
            {
                var images = await _imageService.GetImagesByProductIdAsync(productId);
                return Json(new { success = true, images });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> ManageImages(int? id)
        {
            if (id == null) return NotFound();
            var dto = await _productService.GetProductByIdAsync(id.Value);
            if (dto == null) return NotFound();
            return View(dto);
        }

        private async Task PopulateCategoriesDropDownList(object? selectedCategory = null)
        {
            var categories = await _productService.GetAllCategoriesAsync();
            ViewBag.CategoryId = new SelectList(categories, "CategoryId", "CategoryName", selectedCategory);
        }
    }
}
