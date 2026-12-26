using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace MiningObservatory.Web.ViewModels.Account;

public class RegisterViewModel
{
    [LocalizedRequired("الاسم مطلوب", "Full name is required")]
    [Display(Name = "Name")]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [LocalizedRequired("البريد الإلكتروني مطلوب", "Email address is required")]
    [LocalizedEmail("صيغة البريد الإلكتروني غير صحيحة", "Enter a valid email address")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [LocalizedRequired("كلمة المرور مطلوبة", "Password is required")]
    [DataType(DataType.Password)]
    [LocalizedStringLength(100, 8, "كلمة المرور يجب ألا تقل عن 8 أحرف", "Password must be at least 8 characters")]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    [LocalizedRequired("تأكيد كلمة المرور مطلوب", "Please confirm your password")]
    [DataType(DataType.Password)]
    [LocalizedCompare(nameof(Password), "كلمتا المرور غير متطابقتين", "Passwords do not match")]
    [Display(Name = "ConfirmPassword")]
    public string ConfirmPassword { get; set; } = string.Empty;

    /// <summary>University or CRU only.</summary>
    [LocalizedRequired("نوع الحساب مطلوب", "Account type is required")]
    [Display(Name = "OrganizationType")]
    public string OrganizationType { get; set; } = "University";

    public string? TurnstileToken { get; set; }
}

file static class Loc
{
    public static string Pick(string ar, string en) =>
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("ar", StringComparison.OrdinalIgnoreCase) ? ar : en;
}

public sealed class LocalizedRequiredAttribute : RequiredAttribute
{
    private readonly string _ar;
    private readonly string _en;

    public LocalizedRequiredAttribute(string ar, string en)
    {
        _ar = ar;
        _en = en;
    }

    public override string FormatErrorMessage(string name) => Loc.Pick(_ar, _en);
}

public sealed class LocalizedEmailAttribute : RegularExpressionAttribute
{
    private readonly string _ar;
    private readonly string _en;

    public LocalizedEmailAttribute(string ar, string en)
        : base(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")
    {
        _ar = ar;
        _en = en;
    }

    public override string FormatErrorMessage(string name) => Loc.Pick(_ar, _en);
}

public sealed class LocalizedStringLengthAttribute : StringLengthAttribute
{
    private readonly string _ar;
    private readonly string _en;

    public LocalizedStringLengthAttribute(int maximumLength, int minimumLength, string ar, string en)
        : base(maximumLength)
    {
        MinimumLength = minimumLength;
        _ar = ar;
        _en = en;
    }

    public override string FormatErrorMessage(string name) => Loc.Pick(_ar, _en);
}

public sealed class LocalizedCompareAttribute : CompareAttribute
{
    private readonly string _ar;
    private readonly string _en;

    public LocalizedCompareAttribute(string otherProperty, string ar, string en)
        : base(otherProperty)
    {
        _ar = ar;
        _en = en;
    }

    public override string FormatErrorMessage(string name) => Loc.Pick(_ar, _en);
}
