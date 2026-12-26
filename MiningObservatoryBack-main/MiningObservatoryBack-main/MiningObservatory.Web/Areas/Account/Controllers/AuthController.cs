using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using MiningObservatory.BLL.DTOs.Configration;
using MiningObservatory.BLL.DTOs.Email;
using MiningObservatory.DAL.Entities;
using MiningObservatory.Web.Infrastructure;
using MiningObservatory.Web.Services;
using MiningObservatory.Web.ViewModels.Account;

namespace MiningObservatory.Web.Areas.Account.Controllers;

[Area("Account")]
public class AuthController : Controller
{
    private readonly ICookieSignInService _cookieSignIn;
    private readonly ITurnstileVerifier _turnstile;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmailService _emailService;
    private readonly AppSettings _appSettings;
    private readonly CloudflareTurnstileOptions _turnstileOptions;

    public AuthController(
        ICookieSignInService cookieSignIn,
        ITurnstileVerifier turnstile,
        UserManager<ApplicationUser> userManager,
        IEmailService emailService,
        IOptions<AppSettings> appSettings,
        IOptions<CloudflareTurnstileOptions> turnstileOptions)
    {
        _cookieSignIn = cookieSignIn;
        _turnstile = turnstile;
        _userManager = userManager;
        _emailService = emailService;
        _appSettings = appSettings.Value;
        _turnstileOptions = turnstileOptions.Value;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home", new { area = "Public" });

        ViewData["TurnstileSiteKey"] = _turnstileOptions.SiteKey;
        return View(new RegisterViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken cancellationToken)
    {
        ViewData["TurnstileSiteKey"] = _turnstileOptions.SiteKey;
        var isAr = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName
            .Equals("ar", StringComparison.OrdinalIgnoreCase);

        if (!await _turnstile.VerifyAsync(model.TurnstileToken, HttpContext.Connection.RemoteIpAddress?.ToString(), cancellationToken))
            ModelState.AddModelError(string.Empty, isAr
                ? "فشل التحقق البشري. يرجى المحاولة مرة أخرى."
                : "Human verification failed. Please try again.");

        var role = NormalizeExternalRole(model.OrganizationType);
        if (role is null)
            ModelState.AddModelError(nameof(model.OrganizationType), isAr
                ? "نوع الحساب غير صالح. اختر جامعة (UNI) أو CRU."
                : "Invalid account type. Choose University (UNI) or CRU.");

        if (!ModelState.IsValid)
            return View(model);

        var existing = await _userManager.FindByEmailAsync(model.Email);
        if (existing is not null)
        {
            ModelState.AddModelError(nameof(model.Email), isAr
                ? "هذا البريد مسجّل مسبقاً."
                : "This email is already registered.");
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email.Trim(),
            Email = model.Email.Trim(),
            EmailConfirmed = true,
            // Pending admin approval — CookieSignIn blocks banned users.
            IsBanned = true,
            IsDeleted = false,
            ProfileImageUrl = string.Empty,
            DateJoined = DateTime.UtcNow
        };

        var create = await _userManager.CreateAsync(user, model.Password);
        if (!create.Succeeded)
        {
            foreach (var error in create.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        await _userManager.AddToRoleAsync(user, role!);

        TempData["StatusMessage"] = isAr
            ? "تم استلام طلب التسجيل. سيُفعَّل حسابك بعد موافقة الإدارة من بوابة الحسابات، ثم يمكنك تسجيل الدخول وإدخال البيانات."
            : "Registration received. An administrator must approve your account before you can sign in and enter data.";
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToLocal(returnUrl);

        ViewData["TurnstileSiteKey"] = _turnstileOptions.SiteKey;
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken cancellationToken)
    {
        if (!await _turnstile.VerifyAsync(model.TurnstileToken, HttpContext.Connection.RemoteIpAddress?.ToString(), cancellationToken))
            ModelState.AddModelError(string.Empty, "فشل التحقق البشري. يرجى المحاولة مرة أخرى.");

        if (!ModelState.IsValid)
        {
            ViewData["TurnstileSiteKey"] = _turnstileOptions.SiteKey;
            return View(model);
        }

        var result = await _cookieSignIn.SignInAsync(model.Email, model.Password, model.RememberMe, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "تعذر تسجيل الدخول.");
            ViewData["TurnstileSiteKey"] = _turnstileOptions.SiteKey;
            return View(model);
        }

        return RedirectToRoleHome(result.Roles, model.ReturnUrl);
    }

    /// <summary>Cookie auth <c>LogoutPath</c> and direct navigation use GET.</summary>
    [Authorize]
    [HttpGet]
    public Task<IActionResult> Logout() => SignOutAndRedirectAsync();

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> LogoutPost() => SignOutAndRedirectAsync();

    private async Task<IActionResult> SignOutAndRedirectAsync()
    {
        await _cookieSignIn.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccessDenied(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult ForgotPassword()
    {
        return View(new ForgotPasswordViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model, CancellationToken cancellationToken)
    {
        if (!await _turnstile.VerifyAsync(model.TurnstileToken, HttpContext.Connection.RemoteIpAddress?.ToString(), cancellationToken))
            ModelState.AddModelError(string.Empty, "فشل التحقق البشري. يرجى المحاولة مرة أخرى.");

        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user != null)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var resetLink = $"{_appSettings.ClientUrl}Account/Auth/ResetPassword?email={Uri.EscapeDataString(model.Email)}&token={encodedToken}";
            var body = $@"<p>مرحبًا،</p>
<p>لإعادة تعيين كلمة المرور في مرصد الفجيرة التعديني، انقر الرابط التالي:</p>
<p><a href=""{resetLink}"">إعادة تعيين كلمة المرور</a></p>
<p>Hello, use this link to reset your password: <a href=""{resetLink}"">Reset Password</a></p>";
            await _emailService.SendEmailAsync(model.Email, "Reset Your Password", body);
        }

        TempData["StatusMessage"] = "إذا كان البريد مسجلاً لدينا، ستصلك رسالة لإعادة تعيين كلمة المرور.";
        return RedirectToAction(nameof(ForgotPassword));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult ResetPassword(string? email, string? token)
    {
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token))
            return BadRequest();

        return View(new ResetPasswordViewModel { Email = email, Token = token });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "لم يتم العثور على مستخدم بهذا البريد.");
            return View(model);
        }

        string decodedToken;
        try
        {
            decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(model.Token));
        }
        catch (FormatException)
        {
            ModelState.AddModelError(string.Empty, "رمز إعادة التعيين غير صالح.");
            return View(model);
        }

        var result = await _userManager.ResetPasswordAsync(user, decodedToken, model.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        TempData["StatusMessage"] = "تم تغيير كلمة المرور بنجاح. يمكنك تسجيل الدخول الآن.";
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> ConfirmEmail(string? email, string? token)
    {
        var vm = new ConfirmEmailViewModel { Email = email ?? string.Empty, Token = token ?? string.Empty };
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token))
        {
            vm.Message = "رابط التأكيد غير مكتمل.";
            return View(vm);
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            vm.Message = "المستخدم غير موجود.";
            return View(vm);
        }

        try
        {
            var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
            var result = await _userManager.ConfirmEmailAsync(user, decodedToken);
            vm.Confirmed = result.Succeeded;
            vm.Message = result.Succeeded
                ? "تم تأكيد البريد الإلكتروني بنجاح."
                : "فشل في تأكيد البريد الإلكتروني.";
        }
        catch (FormatException)
        {
            vm.Message = "رمز التأكيد غير صالح.";
        }

        return View(vm);
    }

    private IActionResult RedirectToRoleHome(IReadOnlyList<string> roles, string? returnUrl)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        if (roles.Contains(AuthRoles.Admin) || roles.Contains(AuthRoles.DataEntry)
            || roles.Contains(AuthRoles.University) || roles.Contains(AuthRoles.CRU))
            return Redirect("/portal/dashboard");

        if (roles.Contains(AuthRoles.AccountManager))
            return RedirectToAction("Index", "Management", new { area = "Account" });

        if (roles.Contains(AuthRoles.Company))
            return RedirectToAction("Edit", "Profile", new { area = "Company" });

        return RedirectToAction("Index", "Home", new { area = "Public" });
    }

    private static string? NormalizeExternalRole(string? organizationType)
    {
        if (string.IsNullOrWhiteSpace(organizationType))
            return null;

        return organizationType.Trim().ToUpperInvariant() switch
        {
            "UNIVERSITY" or "UNI" => AuthRoles.University,
            "CRU" => AuthRoles.CRU,
            _ => null
        };
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);
        return RedirectToAction("Index", "Home", new { area = "Public" });
    }
}
