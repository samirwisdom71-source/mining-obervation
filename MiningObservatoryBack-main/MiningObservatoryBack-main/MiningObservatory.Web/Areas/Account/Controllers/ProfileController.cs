using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Exceptions;
using MiningObservatory.DAL.Identity.Services;
using MiningObservatory.Web.ViewModels.Account;

namespace MiningObservatory.Web.Areas.Account.Controllers;

/// <summary>Staff profile (maps to Angular /staff-profile).</summary>
[Area("Account")]
[Authorize]
public class ProfileController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IAuthService _authService;
    private readonly ICompanyProfileService _companyProfileService;

    public ProfileController(
        UserManager<ApplicationUser> userManager,
        IAuthService authService,
        ICompanyProfileService companyProfileService)
    {
        _userManager = userManager;
        _authService = authService;
        _companyProfileService = companyProfileService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        var roles = await _userManager.GetRolesAsync(user);
        var model = new ProfileViewModel
        {
            UserId = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            Roles = roles.ToList(),
            LastLoginDate = user.LastLoginDate,
            LoginCount = user.LoginCount,
            ProfileImageUrl = string.IsNullOrWhiteSpace(user.ProfileImageUrl) ? null : user.ProfileImageUrl.Trim()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ProfileViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        if (!ModelState.IsValid)
            return await IndexWithModel(user, model.ChangePassword);

        try
        {
            await _authService.ChangePasswordAsync(user.Id, model.ChangePassword.CurrentPassword, model.ChangePassword.NewPassword);
            TempData["StatusMessage"] = "تم تغيير كلمة المرور بنجاح.";
            return RedirectToAction(nameof(Index));
        }
        catch (BadRequestException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return await IndexWithModel(user, model.ChangePassword);
        }
    }

    /// <summary>Upload profile image for the signed-in user.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadProfileImage(ProfileViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        if (model.ProfileImage is null || model.ProfileImage.Length == 0)
        {
            TempData["StatusMessage"] = "الرجاء اختيار صورة.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            await _companyProfileService.UpdateUserProfileImageAsync(model.ProfileImage, user.Id);
            TempData["StatusMessage"] = "تم تحديث الصورة بنجاح.";
        }
        catch (BadRequestException ex)
        {
            TempData["StatusMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> IndexWithModel(ApplicationUser user, ChangePasswordViewModel changePassword)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var vm = new ProfileViewModel
        {
            UserId = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            Roles = roles.ToList(),
            LastLoginDate = user.LastLoginDate,
            LoginCount = user.LoginCount,
            ProfileImageUrl = user.ProfileImageUrl,
            ChangePassword = changePassword
        };
        return View("Index", vm);
    }
}
