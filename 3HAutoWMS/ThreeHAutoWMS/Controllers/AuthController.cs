using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThreeHAutoWMS.Data;
using ThreeHAutoWMS.ViewModels;

namespace ThreeHAutoWMS.Controllers;

public class AuthController : Controller
{
    private readonly AppDbContext _db;

    public AuthController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Dashboard");
        }

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.ErrorMessage = "Vui lòng nhập đầy đủ tài khoản và mật khẩu!";
            return View(model);
        }

        var username = model.Username.Trim();
        var password = model.Password.Trim();

        var user = await _db.Users.FirstOrDefaultAsync(u =>
            u.Username == username && u.Password == password);

        if (user == null)
        {
            model.ErrorMessage = "Tài khoản hoặc mật khẩu không chính xác!";
            return View(model);
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.GivenName, user.FullName),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = true,
            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity),
            authProperties);

        var roleLabel = user.Role == "Admin" ? "Quản trị viên (Admin)" : "Nhân viên Thủ kho (Staff)";
        TempData["ToastSuccess"] = $"Xin chào {user.FullName} — Đăng nhập vai trò {roleLabel} thành công!";

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return Redirect(model.ReturnUrl);
        }

        return RedirectToAction("Index", "Dashboard");
    }

    [HttpGet]
    [Authorize]
    public IActionResult AccessDenied(string? returnUrl = null)
    {
        ViewData["PageTitle"] = "Không Có Quyền Truy Cập";
        ViewData["PageSubtitle"] = "Chức năng này chỉ dành cho tài khoản Quản trị viên (Admin)";
        ViewData["DeniedUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }
}

