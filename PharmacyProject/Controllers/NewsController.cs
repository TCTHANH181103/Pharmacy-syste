using ApplicationLayer.DTO;
using ApplicationLayer.Services.Interfaces;
using DomainLayer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PharmacyProject.Controllers
{
    public class NewsController : Controller
    {
        private readonly INewsService _newsService;

        public NewsController(INewsService newsService)
        {
            _newsService = newsService;
        }

        // ===== Public-facing =====
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Public()
        {
            var news = await _newsService.GetActiveNewsAsync();
            return View(news);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Read(int id)
        {
            var item = await _newsService.GetNewsByIdAsync(id);
            if (item == null || !(item.IsActive ?? false)) return NotFound();
            return View(item);
        }

        // ✅ CHANGED: Toggle view based on query param
        // GET: News
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> Index(bool showAll = false)
        {
            ViewBag.ShowAll = showAll; // pass to view for toggle button UI

            var news = showAll
                ? await _newsService.GetAllNewsAsync()
                : await _newsService.GetActiveNewsAsync();

            return View(news);
        }
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> Details(int id)
        {
            var newsItem = await _newsService.GetNewsByIdAsync(id);
            if (newsItem == null)
                return NotFound();

            return View(newsItem);
        }
        [Authorize(Policy = "StaffOnly")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> Create(News news)
        {
            if (ModelState.IsValid)
            {
                news.IsActive ??= false;
                news.CreatedAt = DateTime.Now;
                await _newsService.AddNewsAsync(news);
                return RedirectToAction(nameof(Index));
            }
            return View(news);
        }

        [HttpGet]
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> Edit(int id)
        {
            var newsItem = await _newsService.GetNewsByIdAsync(id);
            if (newsItem == null)
                return NotFound();

            var vm = new NewsDTO
            {
                NewsId = newsItem.NewsId,
                Title = newsItem.Title,
                Summary = newsItem.Summary,
                Content = newsItem.Content,
                ThumbnailUrl = newsItem.ThumbnailUrl,
                IsActive = newsItem.IsActive ?? false
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> Edit(int id, NewsDTO vm)
        {
            if (id != vm.NewsId)
                return NotFound();

            if (ModelState.IsValid)
            {
                var news = await _newsService.GetNewsByIdAsync(id);
                if (news == null) return NotFound();

                // ✅ Fixed: Ensure proper mapping and saving
                news.Title = vm.Title;
                news.Summary = vm.Summary;
                news.Content = vm.Content;
                news.ThumbnailUrl = vm.ThumbnailUrl;
                news.IsActive = vm.IsActive;

                await _newsService.UpdateNewsAsync(news);
                return RedirectToAction(nameof(Index));
            }

            return View(vm);
        }
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            var newsItem = await _newsService.GetNewsByIdAsync(id);
            if (newsItem == null)
                return NotFound();

            return View(newsItem);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _newsService.DeleteNewsAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
