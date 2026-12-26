using System.ComponentModel.DataAnnotations;

namespace MiningObservatory.Web.ViewModels.Account;

public class ProfileViewModel
{
    public string UserId { get; set; } = string.Empty;

    [Display(Name = "اسم المستخدم")]
    public string? UserName { get; set; }

    [Display(Name = "البريد الإلكتروني")]
    public string? Email { get; set; }

    [Display(Name = "الأدوار")]
    public IList<string> Roles { get; set; } = new List<string>();

    [Display(Name = "آخر تسجيل دخول")]
    public DateTime? LastLoginDate { get; set; }

    [Display(Name = "عدد مرات الدخول")]
    public int LoginCount { get; set; }

    [Display(Name = "صورة الملف الشخصي")]
    public string? ProfileImageUrl { get; set; }

    public ChangePasswordViewModel ChangePassword { get; set; } = new();

    [Display(Name = "صورة جديدة")]
    public IFormFile? ProfileImage { get; set; }
}
