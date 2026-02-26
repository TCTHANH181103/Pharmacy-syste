using ApplicationLayer.DTO;
using ApplicationLayer.Helpers;
using ApplicationLayer.Services.Interfaces;
using DomainLayer.Entities;
using EmailServices.Models;
using EmailServices.Services;
using Infrastructure.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace PharmacyProject.Controllers
{
    public class AccountAdminController : Controller
    {
        private readonly IAccountRepository _accountRepo;
        private readonly IAccountService _accountService;
        private readonly IEmailService _emailService;
        private const string DefaultResetPassword = "123456Abc@";

        public AccountAdminController(
            IAccountRepository accountRepo,
            IAccountService accountService,
            IEmailService emailService)
        {
            _accountRepo = accountRepo;
            _accountService = accountService;
            _emailService = emailService;
        }

        // List accounts with search, sort, pagination
        [Authorize(Policy = "AdminOnly")]
        [HttpGet]
        [ActionName("Index")]
        public async Task<IActionResult> List(string? q, string? sortBy, string? sortDir, int page = 1, int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100;

            var query = _accountRepo
                .GetQueryable()
                .Include(u => u.Role)
                .Where(u => u.RoleId != 3)
                .AsQueryable();

            // Search across Username, FullName, Email, Phone, RoleName
            if (!string.IsNullOrWhiteSpace(q))
            {
                var keyword = q.Trim().ToLower();
                query = query.Where(u =>
                    (u.Username ?? "").ToLower().Contains(keyword) ||
                    (u.FullName ?? "").ToLower().Contains(keyword) ||
                    (u.Email ?? "").ToLower().Contains(keyword) ||
                    (u.Phone ?? "").ToLower().Contains(keyword) ||
                    (u.Role != null && (u.Role.RoleName ?? "").ToLower().Contains(keyword))
                );
            }

            // Sorting
            var direction = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase) ? "desc" : "asc";
            switch ((sortBy ?? string.Empty).ToLower())
            {
                case "userid":
                    query = direction == "desc" ? query.OrderByDescending(u => u.UserId) : query.OrderBy(u => u.UserId);
                    break;
                case "username":
                    query = direction == "desc" ? query.OrderByDescending(u => u.Username) : query.OrderBy(u => u.Username);
                    break;
                case "fullname":
                    query = direction == "desc" ? query.OrderByDescending(u => u.FullName) : query.OrderBy(u => u.FullName);
                    break;
                case "email":
                    query = direction == "desc" ? query.OrderByDescending(u => u.Email) : query.OrderBy(u => u.Email);
                    break;
                case "rolename":
                    query = direction == "desc"
                        ? query.OrderByDescending(u => u.Role != null ? u.Role.RoleName : "")
                        : query.OrderBy(u => u.Role != null ? u.Role.RoleName : "");
                    break;
                case "isactive":
                    query = direction == "desc" ? query.OrderByDescending(u => u.IsActive) : query.OrderBy(u => u.IsActive);
                    break;
                default:
                    // Default sort: UserId ASC
                    query = query.OrderBy(u => u.UserId);
                    sortBy = "UserId";
                    direction = "asc";
                    break;
            }

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            if (totalPages == 0) totalPages = 1;
            if (page > totalPages) page = totalPages;

            var users = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.Q = q;
            ViewBag.SortBy = sortBy;
            ViewBag.SortDir = direction;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalCount = totalCount;

            return View(users);
        }

        // Create account
        [HttpGet]
        public IActionResult Create()
        {
            return View(new UserDTO());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserDTO dto)
        {
            bool hasError = false;
            
            if (string.IsNullOrWhiteSpace(dto.Username))
            {
                ViewBag.UsernameError = "Vui lòng nhập tên đăng nhập";
                hasError = true;
            }
            
            if (string.IsNullOrWhiteSpace(dto.FullName))
            {
                ViewBag.FullNameError = "Vui lòng nhập họ và tên";
                hasError = true;
            }
            
            if (string.IsNullOrWhiteSpace(dto.Phone))
            {
                ViewBag.PhoneError = "Vui lòng nhập số điện thoại";
                hasError = true;
            }
            
            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                ViewBag.EmailError = "Vui lòng nhập email";
                hasError = true;
            }
            
            if (string.IsNullOrWhiteSpace(dto.Password))
            {
                ViewBag.PasswordError = "Vui lòng nhập mật khẩu";
                hasError = true;
            }
            
            if (string.IsNullOrWhiteSpace(dto.ConfirmPassword))
            {
                ViewBag.ConfirmPasswordError = "Vui lòng nhập lại mật khẩu";
                hasError = true;
            }
            else if (!string.IsNullOrWhiteSpace(dto.Password) && dto.Password != dto.ConfirmPassword)
            {
                ViewBag.ConfirmPasswordError = "Mật khẩu xác nhận không khớp";
                hasError = true;
            }
            
            if (hasError)
            {
                return View(dto);
            }
            
            if (!ModelState.IsValid)
            {
                foreach (var key in ModelState.Keys)
                {
                    var errors = ModelState[key]?.Errors;
                    if (errors != null && errors.Count > 0)
                    {
                        var errorMsg = errors[0].ErrorMessage;
                        switch (key)
                        {
                            case "Username":
                                ViewBag.UsernameError = errorMsg;
                                break;
                            case "FullName":
                                ViewBag.FullNameError = errorMsg;
                                break;
                            case "Phone":
                                ViewBag.PhoneError = errorMsg;
                                break;
                            case "Email":
                                ViewBag.EmailError = errorMsg;
                                break;
                            case "Password":
                                ViewBag.PasswordError = errorMsg;
                                break;
                            case "ConfirmPassword":
                                ViewBag.ConfirmPasswordError = errorMsg;
                                break;
                        }
                    }
                }
                return View(dto);
            }
            
            if (await _accountService.IsUsernameTakenAsync(dto.Username!))
            {
                ViewBag.UsernameError = "Tên đăng nhập đã tồn tại";
                return View(dto);
            }
            
            if (!string.IsNullOrEmpty(dto.Email) && await _accountService.IsEmailTakenAsync(dto.Email!))
            {
                ViewBag.EmailError = "Email đã tồn tại";
                return View(dto);
            }

            dto.RoleId = 2;
            var user = await _accountService.RegisterUserAsync(dto);
            if (user != null)
            {
                TempData["CreateSuccess"] = "Tạo tài khoản thành công!";
                return RedirectToAction(nameof(Index));
            }
            
            ViewBag.Error = "Tạo tài khoản thất bại";
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetToDefaultAndEmail(int id)
        {
            var user = await _accountRepo.GetByIdAsync<int>(id);
            if (user == null) return NotFound();

            user.PasswordHash = SecurityHelper.ComputeSha256Hash(DefaultResetPassword);
            await _accountRepo.UpdateAsync(user);

            if (!string.IsNullOrWhiteSpace(user.Email))
            {
                var subject = "Đặt lại mật khẩu tài khoản Pharmacy";
                var loginUrl = Url.Action("Login", "Auth", null, Request.Scheme, Request.Host.ToString());
                var content = $"Xin chào {(string.IsNullOrWhiteSpace(user.FullName) ? user.Username : user.FullName)},\n\n" +
                               "Mật khẩu của bạn đã được quản trị viên đặt lại." +
                               $"\nMật khẩu mặc định: {DefaultResetPassword}\n" +
                               $"Vui lòng đăng nhập tại: {loginUrl} rồi đổi mật khẩu mới ngay khi đăng nhập.\n\n" +
                               "Nếu bạn không yêu cầu thao tác này, vui lòng liên hệ hỗ trợ ngay.\n\n" +
                               "Trân trọng,\nPharmacy Store";
                var message = new Message(new[] { user.Email! }, subject, content);
                _emailService.SendEmail(message);
            }

            TempData["ResetSent"] = "Đã đặt lại mật khẩu về mặc định và gửi email cho người dùng.";
            return RedirectToAction(nameof(Index));
        }

        // Block account
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "AdminOnly")]

        public async Task<IActionResult> Block(int id)
        {
            var user = await _accountRepo.GetByIdAsync<int>(id);
            if (user == null) return NotFound();
            user.IsActive = false;
            await _accountRepo.UpdateAsync(user);
            return RedirectToAction(nameof(Index));
        }

        // Unlock account
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "AdminOnly")]

        public async Task<IActionResult> Unlock(int id)
        {
            var user = await _accountRepo.GetByIdAsync<int>(id);
            if (user == null) return NotFound();
            user.IsActive = true;
            await _accountRepo.UpdateAsync(user);
            return RedirectToAction(nameof(Index));
        }

        // Change role
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "AdminOnly")]

        public async Task<IActionResult> ChangeRole(int userId, int roleId)
        {
            if (roleId != 1 && roleId != 2)
                return BadRequest("Invalid role");

            var user = await _accountRepo.GetByIdAsync<int>(userId);
            if (user == null) return NotFound();

            user.RoleId = roleId;
            await _accountRepo.UpdateAsync(user);
            return RedirectToAction(nameof(Index));
        }
    }
}