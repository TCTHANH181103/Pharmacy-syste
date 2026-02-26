using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;

using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using DomainLayer.Entities;
using ApplicationLayer.DTO;
using ApplicationLayer.Services.Interfaces;
using PharmacyProject.Models.ViewModels;
using Microsoft.Extensions.Caching.Memory;
using EmailServices.Services;
using EmailServices.Models;
using System.Security.Cryptography;

namespace PharmacyProject.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly IMemoryCache _cache;
        private readonly IEmailService _emailService;
        private const string DefaultResetPassword = "123456Abc@";
        private const string TempPwdCachePrefix = "tmp_pwd_";

        public AuthController(IAccountService accountService, IMemoryCache cache, IEmailService emailService)
        {
            _accountService = accountService;
            _cache = cache;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            bool hasError = false;
            
            if (string.IsNullOrWhiteSpace(username))
            {
                ViewBag.UsernameError = "Vui lòng nhập tên đăng nhập";
                hasError = true;
            }
            
            if (string.IsNullOrWhiteSpace(password))
            {
                ViewBag.PasswordError = "Vui lòng nhập mật khẩu";
                hasError = true;
            }
            
            if (hasError)
            {
                ViewBag.Username = username;
                return View();
            }

            var user = await _accountService.FindUserByCredentials(username, password);
            if (user != null)
            {
                if (string.Equals(password, DefaultResetPassword))
                {
                    var vm = new ForceChangePasswordViewModel
                    {
                        UserId = user.UserId ?? 0,
                        FullName = user.FullName,
                        Email = user.Email
                    };
                    return View("ForceChangePassword", vm);
                }

                HttpContext.Session.SetString("UserId", (user.UserId ?? 0).ToString());
                HttpContext.Session.SetString("UserName", user.FullName ?? "");
                HttpContext.Session.SetString("UserEmail", user.Email ?? "");
                var hasPassword = await _accountService.HasPasswordAsync(user.UserId ?? 0);
                HttpContext.Session.SetString("IsHasPassword", hasPassword.ToString());

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, (user.UserId ?? 0).ToString()),
                    new Claim(ClaimTypes.Name, user.FullName ?? ""),
                    new Claim(ClaimTypes.Email, user.Email ?? ""),
                    new Claim(ClaimTypes.Role, user.RoleName ?? "Guest")
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                TempData["LoginSuccess"] = "Đăng nhập thành công!";
                var role = user.RoleName?.ToLower();

                if (role == "admin" || role == "staff")
                {
                    return RedirectToAction("Index", "Dashboard");
                }
                else
                {
                    return RedirectToAction("Index", "Home");
                }
            }
            else
            {
                var userByName = await _accountService.FindUserByUsernameAsync(username);
                if (userByName != null)
                {
                    var cacheKey = $"{TempPwdCachePrefix}{userByName.UserId}";
                    if (_cache.TryGetValue<string>(cacheKey, out var tmpPlain))
                    {
                        if (!string.IsNullOrEmpty(tmpPlain) && string.Equals(tmpPlain, password))
                        {
                            _cache.Remove(cacheKey);
                            var vm = new ForceChangePasswordViewModel
                            {
                                UserId = userByName.UserId ?? 0,
                                FullName = userByName.FullName,
                                Email = userByName.Email
                            };
                            HttpContext.Session.SetString("MustChangePassword", "true");
                            return View("ForceChangePassword", vm);
                        }
                    }
                }
            }
            ViewBag.UsernameError = "Tên đăng nhập hoặc mật khẩu không đúng";
            ViewBag.Username = username;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForceChangePassword(ForceChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("ForceChangePassword", model);
            }

            var dto = new ChangePasswordDTO
            {
                UserId = model.UserId,
                CurrentPassword = DefaultResetPassword,
                NewPassword = model.NewPassword!,
                ConfirmPassword = model.ConfirmPassword!
            };

            bool success;
            var mustChange = HttpContext.Session.GetString("MustChangePassword");
            if (mustChange == "true")
            {
                success = await _accountService.SetPasswordAsync(
                    new SetPasswordDTO {
                        UserId = model.UserId,
                        NewPassword = model.NewPassword!
                    });
            }
            else
            {
                success = await _accountService.ChangePasswordAsync(dto);
            }
            if (!success)
            {
                ModelState.AddModelError(string.Empty, "Không thể đổi mật khẩu. Vui lòng thử lại.");
                return View("ForceChangePassword", model);
            }

            var user = await _accountService.FindUserByIdAsync(model.UserId);
            if (user != null)
            {
                HttpContext.Session.SetString("UserId", (user.UserId ?? 0).ToString());
                HttpContext.Session.SetString("UserName", user.FullName ?? "");
                HttpContext.Session.SetString("UserEmail", user.Email ?? "");
                var hasPassword = await _accountService.HasPasswordAsync(user.UserId ?? 0);
                HttpContext.Session.SetString("IsHasPassword", hasPassword.ToString());
            }

            HttpContext.Session.Remove("MustChangePassword");
            TempData["PasswordChanged"] = "Đổi mật khẩu thành công";
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Signup()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Signup(UserDTO dto)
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
            var user = await _accountService.RegisterUserAsync(dto);
            if (user != null)
            {
                TempData["SignupSuccess"] = "Đăng ký tài khoản thành công!";
                return RedirectToAction("Login");
            }
            ViewBag.Error = "Signup failed";
            return View(dto);
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View(new ForgotPasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _accountService.FindUserByEmailAsync(model.Email);
            if (user != null)
            {
                var tempPwd = GenerateStrongTempPassword(12);
                var cacheKey = $"{TempPwdCachePrefix}{user.UserId}";
                _cache.Set(cacheKey, tempPwd, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15)
                });

                var loginUrl = Url.Action("Login", "Auth", null, Request.Scheme, Request.Host.ToString());
                var subject = "Mã đăng nhập tạm thời - Pharmacy";
                var body =
                    $"Xin chào {(string.IsNullOrWhiteSpace(user.FullName) ? user.Username : user.FullName)},\n\n" +
                    "Bạn vừa yêu cầu đặt lại mật khẩu. Dưới đây là mật khẩu tạm thời để đăng nhập:\n" +
                    $"Mật khẩu tạm thời: {tempPwd}\n" +
                    "Lưu ý: Mật khẩu tạm chỉ có hiệu lực 15 phút và chỉ dùng 1 lần. Sau khi đăng nhập, hệ thống sẽ yêu cầu bạn đổi mật khẩu mới ngay.\n\n" +
                    $"Đăng nhập tại: {loginUrl}\n\n" +
                    "Nếu bạn không yêu cầu thao tác này, vui lòng bỏ qua email.\n\n" +
                    "Trân trọng,\nPharmacy Store";

                if (!string.IsNullOrWhiteSpace(user.Email))
                {
                    var message = new Message(new[] { user.Email! }, subject, body);
                    _emailService.SendEmail(message);
                }
            }

            model.EmailSent = true;
            return View(model);
        }

        private static string GenerateStrongTempPassword(int length)
        {
            const string lowers = "abcdefghijklmnopqrstuvwxyz";
            const string uppers = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string digits = "0123456789";
            const string symbols = "!@#$%^&*()-_=+[]{};:,.?";
            var all = lowers + uppers + digits + symbols;
            var rng = RandomNumberGenerator.Create();
            Span<byte> bytes = stackalloc byte[length];
            rng.GetBytes(bytes);
            var chars = new char[length];
            for (int i = 0; i < length; i++)
            {
                chars[i] = all[bytes[i] % all.Length];
            }
            chars[0] = lowers[bytes[0] % lowers.Length];
            if (length > 1) chars[1] = uppers[bytes[1] % uppers.Length];
            if (length > 2) chars[2] = digits[bytes[2] % digits.Length];
            if (length > 3) chars[3] = symbols[bytes[3] % symbols.Length];
            return new string(chars);
        }

        [HttpPost]
        public async Task<IActionResult> LogoutAsync()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            Response.Cookies.Delete("UserId");
            Response.Cookies.Delete("UserName");
            Response.Cookies.Delete("UserEmail");
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult GoogleLogin()
        {
            var properties = new AuthenticationProperties
            {
                RedirectUri = Url.Action("GoogleResponse", "Auth")
            };
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        [HttpGet]
        public async Task<IActionResult> GoogleResponse()
        {
            var result = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            if (!result.Succeeded)
                return RedirectToAction("Login");

            var email = result.Principal?.FindFirst(ClaimTypes.Email)?.Value;
            var name = result.Principal?.FindFirst(ClaimTypes.Name)?.Value;
            var provider = "Google";
            var providerUserId = result.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

            if (!string.IsNullOrEmpty(email))
            {
                var user = await _accountService.FindUserByEmailAsync(email);
                var external = await _accountService.FindUserByEmailExternalLogin(email);
                
                if (user == null)
                {
                    var generatedUsername = await GenerateUniqueUsernameFromEmailAsync(email);
                    await _accountService.RegisterUserAsync(new UserDTO
                    {
                        Username = generatedUsername,
                        Email = email,
                        FullName = name
                    });
                    user = await _accountService.FindUserByEmailAsync(email);
                    
                }
                if (user != null && external == null)
                {
                    var externalLogin = new ExternalLogin
                    {
                        UserId = user.UserId.GetValueOrDefault(),
                        Provider = provider,
                        ProviderUserId = providerUserId,
                        Email = email,
                        DisplayName = name,
                    };
                    await _accountService.AddExternalLoginAsync(externalLogin);
                }
                if (user != null)
                {
                    HttpContext.Session.SetString("UserId", (user.UserId ?? 0).ToString());
                    HttpContext.Session.SetString("UserName", user.FullName ?? "");
                    HttpContext.Session.SetString("UserEmail", user.Email ?? "");
                    var IsHasPassword = await _accountService.HasPasswordAsync(user?.UserId ?? 0);
                    HttpContext.Session.SetString("IsHasPassword", IsHasPassword.ToString());
                }

                var roleName = user?.RoleName ?? "Guest";
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, (user?.UserId ?? 0).ToString()),
                    new Claim(ClaimTypes.Name, user?.FullName ?? name ?? ""),
                    new Claim(ClaimTypes.Email, user?.Email ?? email),
                    new Claim(ClaimTypes.Role, roleName)
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                var role = roleName.ToLowerInvariant();
                if (role == "admin" || role == "staff")
                    return RedirectToAction("Index", "Dashboard");
                return RedirectToAction("Index", "Home");
            }
            return RedirectToAction("Signup");
        }

        private async Task<string> GenerateUniqueUsernameFromEmailAsync(string email)
        {
            var atIndex = email.IndexOf('@');
            var local = atIndex > 0 ? email.Substring(0, atIndex) : email;
            var cleaned = new string(local.Where(c => char.IsLetterOrDigit(c) || c == '.' || c == '_' || c == '-').ToArray());
            if (string.IsNullOrWhiteSpace(cleaned)) cleaned = "user";
            if (cleaned.Length > 20) cleaned = cleaned.Substring(0, 20);

            var candidate = cleaned;
            int suffix = 1;
            while (await _accountService.IsUsernameTakenAsync(candidate))
            {
                var tail = suffix.ToString();
                var baseLen = Math.Min(cleaned.Length, 30 - tail.Length);
                candidate = cleaned.Substring(0, baseLen) + tail;
                suffix++;
                if (suffix > 9999)
                {
                    candidate = $"user{Guid.NewGuid():N}".Substring(0, 30);
                    break;
                }
            }
            return candidate;
        }

        [HttpGet]
        public IActionResult AccessDenied(string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }
    }
}