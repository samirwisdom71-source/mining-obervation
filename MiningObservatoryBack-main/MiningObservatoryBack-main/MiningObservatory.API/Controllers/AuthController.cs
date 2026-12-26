using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using MiningObservatory.BLL.DTOs.Company;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.DAL.Identity.Models;
using MiningObservatory.DAL.Identity.Services;
using System.Text;
using MiningObservatory.DAL.Entities;
using Microsoft.Extensions.Options;
using MiningObservatory.BLL.DTOs.Configration;
using MiningObservatory.BLL.DTOs.Email;
using MiningObservatory.BLL.DTOs.Auth;
using MiningObservatory.API.Helper;
using System.Text.Json;


namespace MiningObservatory.API.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public ICompanyProfileService _companyProfileService { get; }
        public UserManager<ApplicationUser> _userManager { get; }
        public IEmailService _emailService { get; }
        public IOptions<CloudflareTurnstileOptions> _options { get; }

        private readonly AppSettings _appSettings;

        public AuthController(
            IAuthService authService,
            ICompanyProfileService companyProfileService,
            UserManager<ApplicationUser> userManager,
            IOptions<AppSettings> appSettings,
            IEmailService emailService,
            IOptions<CloudflareTurnstileOptions> options


            )


        {
            _authService = authService;
            _companyProfileService = companyProfileService;
            _userManager = userManager;
            _emailService = emailService;
            _options = options;
            _appSettings = appSettings.Value;
        }

        // Temporarily removed [Authorize] to allow creating admin user
        // TODO: Re-enable authorization after admin is created
        // [Authorize(Roles = "Admin,AccountManager")]
        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync([FromBody] RegisterModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.RegisterAsync(model, model.Role);

            if (!result.IsAuthenticated)
            {
                // If the user was created but not authenticated (e.g., needs email confirmation)
                if (!string.IsNullOrEmpty(result.Email))
                    return Ok(result); // Return 200 with message like "Please confirm your email"

                return BadRequest(result.Message); // For actual registration errors
            }

            return Ok(result);
        }
        [Authorize(Roles = "Admin,AccountManager")]
        [HttpPost("registerCompany")]
        public async Task<IActionResult> RegisterCompanyAsync([FromForm] CreateCompanyProfileRequest model)
        {
            var result = await _companyProfileService.CreateCompanyProfileAsync(model);
            if (result == null || !result.IsSuccess)
                return BadRequest(new { error = result?.ErrorMessage ?? "فشل إنشاء حساب الشركة." });
            return Ok(result);
        }

        [HttpPost("token")]
        public async Task<IActionResult> GetTokenAsync([FromBody] TokenRequestModel model)
        {
            // Bypass Turnstile for development (when token is empty or "bypass")
            // TODO: Remove this bypass for production
            if (!string.IsNullOrEmpty(model.TurnstileToken) && model.TurnstileToken != "bypass")
            {
                var isHuman = await VerifyTurnstileTokenAsync(model.TurnstileToken, HttpContext.Connection.RemoteIpAddress?.ToString());
                if (!isHuman)
                    return BadRequest(new { message = "Failed human verification." });
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.GetTokenAsync(model);

            if (!result.IsAuthenticated)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("addrole")]
        public async Task<IActionResult> AddRoleAsync([FromBody] AddRoleModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.AddRoleAsync(model);

            if (!string.IsNullOrEmpty(result))
                return BadRequest(result);

            return Ok(model);
        }

        [HttpGet("users-with-roles")]
        public async Task<IActionResult> GetUsersWithRoles(int page = 1, int size = 10)
        {
            var usersWithRoles = await _authService.GetUsersWithRolesPagedAsync(page, size);
            return Ok(usersWithRoles);
        }
        [Authorize(Roles = "Admin,AccountManager")]

        [HttpPut("ban-user/{Id}")]
        public async Task<IActionResult> BanUser(String Id, bool AccountStatus)
        {
            await _authService.BanUser(Id, AccountStatus);
            return Ok();
        }


        [Authorize(Roles = "Admin,AccountManager")]
        [HttpPost("admin-reset-password")]
        public async Task<IActionResult> AdminResetPasswordCommand([FromBody] AdminResetPasswordModel adminResetPassword)
        {
            await _authService.AdminResetPassword(adminResetPassword);
            return Ok();
        }

        [Authorize(Roles = "Company,Admin,AccountManager")]
        [HttpPut("UpdateCompanyProfileImage/{CompanyId}")]
        public async Task<IActionResult> UpdateCompanyProfileImageِ(IFormFile CompanyProfileImage, int CompanyId)
        {
            await _companyProfileService.UpdateCompanyProfileImageAsync(CompanyProfileImage, CompanyId);
            return Ok();
        }

        [Authorize]
        [HttpPost("update-user-profile-image")]
        public async Task<IActionResult> UpdateUserProfileImage(IFormFile image)
        {
            var userId = User.FindFirst("uid")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var imageUrl = await _companyProfileService.UpdateUserProfileImageAsync(image, userId);
            return Ok(new { message = "تم تحديث صورة المستخدم", imageUrl });
        }


        [HttpGet("GetUsersByRole")]
        public async Task<IActionResult> GetUsersByRole(string role = "Company", int page = 1, int size = 10)
        {
            var rslt = await _authService.GetUsersByRole(role, page, size);
            return Ok(rslt);
        }

        [HttpGet("role-counts")]
        //[Authorize(Roles = "Admin,AccountManager")]
        public async Task<IActionResult> GetUserCountsByRole()
        {
            var roleCounts = await _authService.GetUserCountsByRoleAsync();
            return Ok(roleCounts);
        }
        [HttpPost("request-password-reset")]
        public async Task<IActionResult> RequestPasswordReset([FromBody] ForgotPasswordDto model)
        {
            // Bypass Turnstile for development (when token is empty or "bypass")
            // TODO: Remove this bypass for production
            if (!string.IsNullOrEmpty(model.TurnstileToken) && model.TurnstileToken != "bypass")
            {
                var isHuman = await VerifyTurnstileTokenAsync(model.TurnstileToken, HttpContext.Connection.RemoteIpAddress?.ToString());
                if (!isHuman)
                    return BadRequest(new { message = "Failed human verification." });
            }

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return NotFound("No user found with this email.");

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            var resetLink = $"{_appSettings.ClientUrl}reset-password?email={model.Email}&token={encodedToken}";

            string logoUrl = "https://fmo.fnrc.gov.ae/images/logo.png"; // replace with your actual logo URL
            string body = $@"
<!DOCTYPE html>
<html lang='ar' dir='rtl'>
<head>
    <meta charset='UTF-8'>
    <title>Password Reset</title>
</head>
<body style='font-family: Tahoma, Arial, sans-serif; background-color: #f2f6fc; margin: 0; padding: 0;'>

    <table width='100%' cellpadding='0' cellspacing='0' style='max-width: 800px; margin: 40px auto; background-color: #ffffff; border: 1px solid #ddd; border-radius: 10px; box-shadow: 0 4px 20px rgba(0, 0, 0, 0.05); overflow: hidden;'>

        <!-- Header -->
        <tr>
            <td colspan='2' style='background-color: #ffffff; padding: 30px; text-align: center;'>
                <img src='{logoUrl}' alt='Fujairah Mining Observatory' style='max-height: 70px; margin-bottom: 15px;' />
                <h2 style='margin: 0; color: #4A2A25;'>Password Reset | إعادة تعيين كلمة المرور</h2>
            </td>
        </tr>

        <!-- Body -->
        <tr>
            <!-- Arabic Content -->
            <td style='width: 50%; border-left: 1px solid #ddd; padding: 30px; color: #4A2A25; direction: rtl; text-align: right; vertical-align: top;'>
                <p style='font-size: 16px;'>مرحبًا،</p>
                <p style='font-size: 15px; line-height: 1.8;'>
                    لقد تم استلام طلب لإعادة تعيين كلمة المرور الخاصة بك في نظام <strong>مرصد الفجيرة التعديني</strong>.
                    يرجى النقر على الزر أدناه لإنشاء كلمة مرور جديدة. هذا الرابط صالح لفترة زمنية محدودة.
                </p>
                <div style='text-align: center; margin: 30px 0;'>
                    <a href='{resetLink}' style='background-color: #4A2A25; color: #ffffff; padding: 14px 20px; font-size: 14px; text-decoration: none; border-radius: 8px; font-weight: bold;'>إعادة تعيين كلمة المرور</a>
                </div>
                <p style='font-size: 14px; color: #777;'>إذا لم تطلب إعادة تعيين كلمة المرور، يمكنك تجاهل هذه الرسالة بأمان.</p>
            </td>

            <!-- English Content -->
            <td style='width: 50%; padding: 30px; color: #4A2A25; direction: ltr; text-align: left; vertical-align: top;'>
                <p style='font-size: 16px;'>Hello,</p>
                <p style='font-size: 15px; line-height: 1.8;'>
                    A request to reset your password for the <strong>Fujairah Mining Observatory</strong> system has been received.
                    Please click the button below to create a new password. This link is valid for a limited time only.
                </p>
                <div style='text-align: center; margin: 30px 0;'>
                    <a href='{resetLink}' style='background-color: #4A2A25; color: #ffffff; padding: 14px 20px; font-size: 14px; text-decoration: none; border-radius: 8px; font-weight: bold;'>Reset Password</a>
                </div>
                <p style='font-size: 14px; color: #777;'>If you did not request a password reset, you can safely ignore this email.</p>
            </td>
        </tr>

        <!-- Footer -->
        <tr>
            <td colspan='2' style='background-color: #f7f7f7; text-align: center; padding: 20px; color: #999; font-size: 12px;'>
                &copy; {(DateTime.Now.Year)} Fujairah Mining Observatory | مرصد الفجيرة التعديني<br/>
                <a href='{_appSettings.ClientUrl}' style='color: #4A2A25; text-decoration: none;'>Visit the Platform | زيارة المنصة</a>
            </td>
        </tr>
    </table>

</body>
</html>";

            await _emailService.SendEmailAsync(model.Email, "Reset Your Password", body);
            return Ok();
        }
        [HttpPost("confirm-password-reset")]
        public async Task<IActionResult> ConfirmPasswordReset([FromBody] ConfirmResetPasswordRequest model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return NotFound("No user found with this email.");

            if (string.IsNullOrEmpty(model.Token))
                return BadRequest(new { error = "Token is required." });

            string decodedToken;
            try
            {
                // decode the token from Base64Url
                decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(model.Token));
            }
            catch (FormatException)
            {
                return BadRequest(new { error = "Invalid token format. The token must be a valid Base-64 URL encoded string." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = $"Error decoding token: {ex.Message}" });
            }

            var result = await _userManager.ResetPasswordAsync(user, decodedToken, model.NewPassword);

            if (result.Succeeded)
                return Ok();

            var errors = result.Errors.Select(e => e.Description).ToArray();
            return BadRequest(new { message = string.Join(" - ", errors) });
        }

      
        [HttpPost("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailRequest model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return NotFound(new { message = "المستخدم غير موجود" });

            if (string.IsNullOrEmpty(model.Token))
                return BadRequest(new { error = "Token is required." });

            string decodedToken;
            try
            {
                // decode the token from Base64Url
                decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(model.Token));
            }
            catch (FormatException)
            {
                return BadRequest(new { error = "Invalid token format. The token must be a valid Base-64 URL encoded string." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = $"Error decoding token: {ex.Message}" });
            }

            var result = await _userManager.ConfirmEmailAsync(user, decodedToken);

            return result.Succeeded ? Ok(new {message= "تم تأكيد البريد الإلكتروني بنجاح" }) : BadRequest(new { message = "فشل في تأكيد البريد الإلكتروني" });
        }

        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordModel model)
        {
            var userId = User.FindFirst("uid")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { message = "Invalid user context." });

            await _authService.ChangePasswordAsync(userId, model.CurrentPassword, model.NewPassword);
            return Ok(new { message = "تم تغيير كلمة المرور بنجاح." });
        }
        [Authorize]
        [HttpGet("user-activity-stats")]
        public async Task<IActionResult> GetUserActivityStats()
        {
            var userId = User.FindFirst("uid")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound();

            return Ok(new ActivityStatsDto
            {
                LastLoginDate = user.LastLoginDate,
                LoginCount = user.LoginCount,
                ProfileImage= user.ProfileImageUrl
            });
        }




  

        public async Task<bool> VerifyTurnstileTokenAsync(string token, string remoteIp = null)
        {
            var secret = _options.Value.SecretKey;

            using var client = new HttpClient();
            var values = new Dictionary<string, string>
            {
                { "secret", secret },
                { "response", token }
            };

            if (!string.IsNullOrEmpty(remoteIp))
                values.Add("remoteip", remoteIp);

            var content = new FormUrlEncodedContent(values);
            var response = await client.PostAsync("https://challenges.cloudflare.com/turnstile/v0/siteverify", content);
            var jsonString = await response.Content.ReadAsStringAsync();

            var result = JsonSerializer.Deserialize<TurnstileResponse>(jsonString);
            return result?.success == true;
        }

    }
}


