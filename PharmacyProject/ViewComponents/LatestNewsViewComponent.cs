using ApplicationLayer.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace PharmacyProject.ViewComponents
{
    public class LatestNewsViewComponent : ViewComponent
    {
        private readonly INewsService _newsService;

        public LatestNewsViewComponent(INewsService newsService)
        {
            _newsService = newsService;
        }

        public async Task<IViewComponentResult> InvokeAsync(int take = 3)
        {
            var list = await _newsService.GetActiveNewsAsync();
            var latest = list
                .OrderByDescending(n => n.CreatedAt)
                .Take(take)
                .ToList();
            return View(latest);
        }
    }
}



