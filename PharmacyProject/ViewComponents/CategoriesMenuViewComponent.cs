using ApplicationLayer.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace PharmacyProject.ViewComponents
{
    public class CategoriesMenuViewComponent : ViewComponent
    {
        private readonly ICategoryService _categoryService;
        public CategoriesMenuViewComponent(ICategoryService categoryService)
            => _categoryService = categoryService;

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var roots = await _categoryService.GetRootWithChildrenAsync();
            return View(roots);
        }
    }
}
