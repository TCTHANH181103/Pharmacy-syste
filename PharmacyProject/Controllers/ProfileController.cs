using ApplicationLayer.DTO;
using ApplicationLayer.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PharmacyProject.Models.ViewModels;

namespace PharmacyProject.Controllers
{
    public class ProfileController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly IImageService _imageService;

        public ProfileController(IAccountService accountService, IImageService imageService)
        {
            _accountService = accountService;
            _imageService = imageService;
        }

        private bool TryGetCurrentUserId(out int userId)
        {
            userId = 0;
            var idString = HttpContext.Session.GetString("UserId");
            return !string.IsNullOrEmpty(idString) && int.TryParse(idString, out userId);
        }

        [HttpGet]
        [Authorize(Policy = "CustomerOnly")]
        public async Task<IActionResult> Index()
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return RedirectToAction("Login", "Auth");
            }

            var profile = await _accountService.FindUserByIdAsync(userId);
            if (profile == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Auth");
            }

            var vm = new UserProfileDTO
            {
                UserId = (int)profile.UserId,
                Username = profile.Username,
                FullName = profile.FullName,
                Email = profile.Email,
                Phone = profile.Phone,
                Address = profile.Address,
                DateOfBirth = profile.DateOfBirth,
                AvatarUrl = profile.AvatarUrl,
                IsActive = profile.IsActive,
                RoleName = profile.RoleName
            };

            ViewBag.ProfileSidebar = new ProfileSidebarViewModel
            {
                FullName = vm.FullName,
                AvatarUrl = vm.AvatarUrl,
                ActiveSection = "index"
            };

            return View(vm);
        }

        [HttpGet]
        [Authorize(Policy = "CustomerOnly")]
        public async Task<IActionResult> Edit()
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return RedirectToAction("Login", "Auth");
            }

            var profile = await _accountService.FindUserByIdAsync(userId);
            if (profile == null)
            {
                return RedirectToAction(nameof(Index));
            }

            var vm = new ProfileEditViewModel
            {
                UserId = (int)profile.UserId,
                Username = profile.Username,
                FullName = profile.FullName,
                Email = profile.Email,
                Phone = profile.Phone,
                Address = profile.Address,
                DateOfBirth = profile.DateOfBirth,
                AvatarUrl = profile.AvatarUrl
            };

            ViewBag.ProfileSidebar = new ProfileSidebarViewModel
            {
                FullName = vm.FullName,
                AvatarUrl = vm.AvatarUrl,
                ActiveSection = "index"
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "CustomerOnly")]
        public async Task<IActionResult> Edit(ProfileEditViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ProfileSidebar = new ProfileSidebarViewModel
                {
                    FullName = vm.FullName,
                    AvatarUrl = vm.AvatarUrl,
                    ActiveSection = "index"
                };
                var fresh = await _accountService.FindUserByIdAsync(vm.UserId);
                if (fresh != null)
                {
                    vm.Username = fresh.Username;
                }
                return View(vm);
            }

            var user = await _accountService.FindUserByIdAsync(vm.UserId);
            if (user == null)
            {
                return RedirectToAction(nameof(Index));
            }

            if (!string.IsNullOrWhiteSpace(vm.Email)
                && !string.Equals(vm.Email, user.Email, StringComparison.OrdinalIgnoreCase))
            {
                var duplicate = await _accountService.FindUserByEmailAsync(vm.Email);
                if (duplicate != null)
                {
                    ModelState.AddModelError("Email", "Email đã được sử dụng bởi tài khoản khác");
                    ViewBag.ProfileSidebar = new ProfileSidebarViewModel
                    {
                        FullName = vm.FullName,
                        AvatarUrl = vm.AvatarUrl,
                        ActiveSection = "index"
                    };
                    return View(vm);
                }
            }

            if (vm.AvatarFile != null && vm.AvatarFile.Length > 0)
            {
                try
                {
                    await using var stream = vm.AvatarFile.OpenReadStream();
                    var uploadedUrl = await _imageService.UploadAvatarAsync(stream, vm.AvatarFile.FileName, vm.AvatarFile.ContentType);
                    vm.AvatarUrl = uploadedUrl;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("AvatarFile", $"Không thể tải ảnh: {ex.Message}");
                    ViewBag.ProfileSidebar = new ProfileSidebarViewModel
                    {
                        FullName = vm.FullName,
                        AvatarUrl = vm.AvatarUrl,
                        ActiveSection = "index"
                    };
                    return View(vm);
                }
            }

            var updateDto = new UserProfileUpdateDTO
            {
                UserId = vm.UserId,
                FullName = vm.FullName,
                Email = vm.Email,
                Phone = vm.Phone,
                Address = vm.Address,
                DateOfBirth = vm.DateOfBirth,
                AvatarUrl = vm.AvatarUrl
            };

            await _accountService.UpdateUserAsync(updateDto);
            TempData["ProfileUpdated"] = "Cập nhật hồ sơ thành công";

            if (!string.IsNullOrWhiteSpace(vm.FullName))
            {
                HttpContext.Session.SetString("UserName", vm.FullName);
            }
            if (!string.IsNullOrWhiteSpace(vm.Email))
            {
                HttpContext.Session.SetString("UserEmail", vm.Email);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Policy = "CustomerOnly")]
        public async Task<IActionResult> ChangePassword()
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return RedirectToAction("Login", "Auth");
            }

            var dto = new ChangePasswordDTO
            {
                UserId = userId
            };

            var profile = await _accountService.FindUserByIdAsync(userId);
            if (profile == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Auth");
            }

            ViewBag.ProfileSidebar = new ProfileSidebarViewModel
            {
                FullName = profile.FullName,
                AvatarUrl = profile.AvatarUrl,
                ActiveSection = "password"
            };

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "CustomerOnly")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDTO dto)
        {
            var profile = await _accountService.FindUserByIdAsync(dto.UserId);
            if (profile == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Auth");
            }

            ViewBag.ProfileSidebar = new ProfileSidebarViewModel
            {
                FullName = profile.FullName,
                AvatarUrl = profile.AvatarUrl,
                ActiveSection = "password"
            };

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var success = await _accountService.ChangePasswordAsync(dto);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, "Mật khẩu hiện tại không đúng");
                return View(dto);
            }

            // Update session after password change
            var hasPassword = await _accountService.HasPasswordAsync(dto.UserId);
            HttpContext.Session.SetString("IsHasPassword", hasPassword.ToString());

            TempData["PasswordChanged"] = "Đổi mật khẩu thành công";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Policy = "CustomerOnly")]
        public async Task<IActionResult> SetPassword()
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return RedirectToAction("Login", "Auth");
            }

            // Check if user already has a password
            var hasPassword = await _accountService.HasPasswordAsync(userId);
            if (hasPassword)
            {
                TempData["Error"] = "Bạn đã có mật khẩu. Vui lòng sử dụng chức năng 'Đổi mật khẩu'.";
                return RedirectToAction(nameof(Index));
            }

            var profile = await _accountService.FindUserByIdAsync(userId);
            if (profile == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Auth");
            }

            var dto = new SetPasswordDTO
            {
                UserId = userId
            };

            ViewBag.ProfileSidebar = new ProfileSidebarViewModel
            {
                FullName = profile.FullName,
                AvatarUrl = profile.AvatarUrl,
                ActiveSection = "password"
            };

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "CustomerOnly")]
        public async Task<IActionResult> SetPassword(SetPasswordDTO dto)
        {
            var profile = await _accountService.FindUserByIdAsync(dto.UserId);
            if (profile == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Auth");
            }

            ViewBag.ProfileSidebar = new ProfileSidebarViewModel
            {
                FullName = profile.FullName,
                AvatarUrl = profile.AvatarUrl,
                ActiveSection = "password"
            };

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            // Check again if user already has password
            var hasPassword = await _accountService.HasPasswordAsync(dto.UserId);
            if (hasPassword)
            {
                ModelState.AddModelError(string.Empty, "Bạn đã có mật khẩu. Vui lòng sử dụng chức năng 'Đổi mật khẩu'.");
                return View(dto);
            }

            var success = await _accountService.SetPasswordAsync(dto);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, "Không thể thiết lập mật khẩu. Vui lòng thử lại.");
                return View(dto);
            }

            // Update session after setting password (now user has password = true)
            HttpContext.Session.SetString("IsHasPassword", "True");

            TempData["PasswordSet"] = "Thiết lập mật khẩu thành công! Bây giờ bạn có thể đăng nhập bằng tên đăng nhập và mật khẩu.";
            return RedirectToAction(nameof(Index));
        }
    }
}

