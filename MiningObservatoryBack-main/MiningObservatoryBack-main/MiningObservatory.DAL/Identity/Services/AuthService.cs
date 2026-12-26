using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MiningObservatory.BLL.DTOs.Auth;
using MiningObservatory.BLL.Services;
using MiningObservatory.DAL.Data;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Exceptions;
using MiningObservatory.DAL.Identity.Models;
using MiningObservatory.DAL.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MiningObservatory.BLL.DTOs.Email;
using MiningObservatory.BLL.DTOs.Configration;
using Microsoft.AspNetCore.WebUtilities;
using System;


namespace MiningObservatory.DAL.Identity.Services
{
    public class AuthService : IAuthService
    {
        private static readonly Dictionary<string, string> RoleNameMap = new()
        {
            { "Admin", "مدير" },
            { "Company", "شركة" },
            { "DataEntry", "مدخل بيانات" },
            { "AccountManager", "مديري الحسابات" },
            { "University", "جامعة (UNI)" },
            { "CRU", "CRU" },
        };
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly JWT _jwt;
        private readonly IServiceScopeFactory _scopeFactory;

        public ApplicationContext _applicationContext { get; }
        public AppSettings _appSettings { get; }
        public IEmailService _emailService { get; }

        public AuthService(UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IOptions<JWT> jwt, 
            ApplicationContext applicationContext,
            IServiceScopeFactory scopeFactory,
            IOptions<AppSettings> appSettings,
            IEmailService emailService
       





            )
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _applicationContext = applicationContext;
            _scopeFactory = scopeFactory;
            _appSettings = appSettings.Value;
            _emailService = emailService;
            _jwt = jwt.Value;
        }

        //public async Task<AuthModel> RegisterAsync(RegisterModel model, string role)
        //{
        //    var userName = model.Email.Split("@")[0];
        //    model.Username = userName;

        //    if (await _userManager.FindByEmailAsync(model.Email) is not null)
        //        return new AuthModel { Message = "البريد الإلكتروني مسجل بالفعل!" };

        //    if (await _userManager.FindByNameAsync(model.Username) is not null)
        //        return new AuthModel { Message = "اسم المستخدم مسجل بالفعل!" };

        //    var user = new ApplicationUser
        //    {
        //        UserName = model.Username,
        //        Email = model.Email,
        //    };

        //    var result = await _userManager.CreateAsync(user, model.Password);

        //    if (!result.Succeeded)
        //    {
        //        var errors = string.Empty;

        //        foreach (var error in result.Errors)
        //            errors += $"{error.Description},";

        //        return new AuthModel { Message = errors };
        //    }

        //    await _userManager.AddToRoleAsync(user, role);

        //    var jwtSecurityToken = await CreateJwtToken(user);

        //    return new AuthModel
        //    {
        //        Email = user.Email,
        //        ExpiresOn = jwtSecurityToken.ValidTo,
        //        IsAuthenticated = true,
        //        UserId = user.Id,
        //        Roles = new List<string> { role },
        //        Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken),
        //        Username = user.UserName
        //    };
        //}






        public async Task<AuthModel> RegisterAsync(RegisterModel model, string role)
        {
            var userName = model.Email.Split("@")[0];
            model.Username = userName;

            if (await _userManager.FindByEmailAsync(model.Email) is not null)
                return new AuthModel { Message = "البريد الإلكتروني مسجل بالفعل!" };

            if (await _userManager.FindByNameAsync(model.Username) is not null)
                return new AuthModel { Message = "اسم المستخدم مسجل بالفعل!" };

            var user = new ApplicationUser
            {
                UserName = model.Username,
                Email = model.Email,
                ProfileImageUrl=" "
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return new AuthModel { Message = errors };
            }

            await _userManager.AddToRoleAsync(user, role);

            // ✅ Generate email confirmation token
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            // ✅ Build confirmation link
            var confirmationLink = $"{_appSettings.ClientUrl}confirm-email?email={user.Email}&token={encodedToken}";

            // ✅ Send confirmation email
            var emailBody = $@"
<div style='font-family: Tahoma, sans-serif; max-width: 600px; margin: auto; border: 1px solid #ddd; border-radius: 10px; background-color: #f9f9f9;'>
    <div style='text-align: center; padding: 20px;'>
        <img src='https://fmo.fnrc.gov.ae/images/logo.png' alt='Organization Logo' style='height: 60px;' />
    </div>

    <!-- Arabic section -->
    <div style='padding: 20px; border-top: 1px solid #ccc; direction: rtl; text-align: right;'>
        <h2 style='color: #333;'>مرحبًا {user.UserName}،</h2>
        <p style='font-size: 15px; color: #555; line-height: 1.6;'>
            شكرًا لتسجيلك في مرصد الفجيرة التعديني. لتفعيل حسابك، يرجى النقر على الزر أدناه لتأكيد بريدك الإلكتروني.
        </p>
        <div style='text-align: center; margin: 20px 0;'>
            <a href='{confirmationLink}' style='display: inline-block; padding: 12px 20px; background-color: #4A2A25; color: white; text-decoration: none; border-radius: 5px; font-size: 14px; transition: background-color 0.3s;'>تأكيد البريد الإلكتروني</a>
        </div>
        <p style='font-size: 13px; color: #999;'>إذا لم تقم بإنشاء هذا الحساب، يمكنك تجاهل هذه الرسالة.</p>
        <p style='font-size: 12px; color: #ccc; margin-top: 30px;'>تحياتنا،<br/>فريق الدعم</p>
    </div>

    <!-- English section -->
    <div style='padding: 20px; border-top: 1px solid #ccc; text-align: left;'>
        <h2 style='color: #333;'>Hello {user.UserName},</h2>
        <p style='font-size: 15px; color: #555; line-height: 1.6;'>
            Thank you for registering with Fujairah Mining Observatory. To activate your account, please click the button below to confirm your email address.
        </p>
        <div style='text-align: center; margin: 20px 0;'>
            <a href='{confirmationLink}' style='display: inline-block; padding: 12px 20px; background-color: #4A2A25; color: white; text-decoration: none; border-radius: 5px; font-size: 14px; transition: background-color 0.3s;'>Confirm Email</a>
        </div>
        <p style='font-size: 13px; color: #999;'>If you did not create this account, you can safely ignore this email.</p>
        <p style='font-size: 12px; color: #ccc; margin-top: 30px;'>Best regards,<br/>Support Team</p>
    </div>
</div>";




            await _emailService.SendEmailAsync(user.Email, "تأكيد البريد الإلكتروني", emailBody);

            // ✅ Return model (IsAuthenticated = false until email confirmed)
            return new AuthModel
            {
                Email = user.Email,
                UserId=user.Id,
                IsAuthenticated = false,
                Message = "تم إنشاء الحساب. يرجى التحقق من بريدك الإلكتروني لتأكيد الحساب.",
                Username = user.UserName
            };
        }


        public async Task<AuthModel> GetTokenAsync(TokenRequestModel model)
        {
            var authModel = new AuthModel();

            var user = await _userManager.FindByEmailAsync(model.Email);
            
            if (user is null || !await _userManager.CheckPasswordAsync(user, model.Password))
            {
                authModel.Message = "البريد الإلكتروني أو كلمة المرور غير صحيحة!";
                return authModel;
            }

            var uaeTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Arabian Standard Time");
            user.LastLoginDate = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, uaeTimeZone);
            user.LoginCount += 1;

            // Bypass email confirmation check for development
            // TODO: Remove this bypass for production
            #if DEBUG
            // Skip email confirmation check in development
            #else
            if (!await _userManager.IsEmailConfirmedAsync(user))
            {
                authModel.Message = "يرجى تأكيد بريدك الإلكتروني قبل تسجيل الدخول.";
                return authModel;
            }
            #endif

            if (user.IsBanned)
            {
                authModel.Message = "عذرًا، تم حظر حسابك. يُرجى التواصل مع فريق الدعم للحصول على مزيد من التفاصيل.";
                return authModel;
            }

            var jwtSecurityToken = await CreateJwtToken(user);
            var rolesList = await _userManager.GetRolesAsync(user);
            await _userManager.UpdateAsync(user);
            authModel.IsAuthenticated = true;
            authModel.Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
            authModel.Email = user.Email;
            authModel.UserId = user.Id;
            authModel.Username = user.UserName;
            authModel.ExpiresOn = jwtSecurityToken.ValidTo;
            authModel.Roles = rolesList.ToList();

            return authModel;
        }

        public async Task<string> AddRoleAsync(AddRoleModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);

            if (user is null || !await _roleManager.RoleExistsAsync(model.Role))
                return "Invalid user ID or Role";

            if (await _userManager.IsInRoleAsync(user, model.Role))
                return "User already assigned to this role";

            var result = await _userManager.AddToRoleAsync(user, model.Role);

            return result.Succeeded ? string.Empty : "Sonething went wrong";
        }

        private async Task<JwtSecurityToken> CreateJwtToken(ApplicationUser user)
        {
            var userClaims = await _userManager.GetClaimsAsync(user);
            var roles = await _userManager.GetRolesAsync(user);
            var roleClaims = new List<Claim>();

            foreach (var role in roles)
                roleClaims.Add(new Claim("roles", role));

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("uid", user.Id)
            }
            .Union(userClaims)
            .Union(roleClaims);

            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

            var jwtSecurityToken = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: DateTime.Now.AddDays(_jwt.DurationInDays),
                signingCredentials: signingCredentials);

            return jwtSecurityToken;
        }

        public async Task<PagedEntityResponseDto<UserWithRolesDto>> GetUsersWithRolesPagedAsync(int page, int size)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
            var response = new PagedEntityResponseDto<UserWithRolesDto>();

            var usersQuery = db.Users.AsNoTracking().Where(x => !x.IsDeleted);
            var totalUsers = await usersQuery.CountAsync();

            var paginator = PaginationService.GetPaginationMetadata(page, size, totalUsers);

            response.PageSize = size;
            response.Page = page;
            response.NoRecords = paginator.NoRecords;
            response.TotalRecords = paginator.TotalRecords;
            response.TotalPages = paginator.TotalPages;

            var users = await usersQuery
                .OrderBy(u => u.UserName)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(user => new
                {
                    user.Id,
                    user.Email,
                    user.IsBanned,
                    user.DateJoined,
                    user.EmailConfirmed
                })
                .ToListAsync();

            if (users.Count == 0)
            {
                response.data = [];
                return response;
            }

            var userIds = users.Select(u => u.Id).ToList();
            var roleRows = await (
                from ur in db.UserRoles.AsNoTracking()
                join r in db.Roles.AsNoTracking() on ur.RoleId equals r.Id
                where userIds.Contains(ur.UserId)
                select new { ur.UserId, RoleName = r.Name }
            ).ToListAsync();

            var rolesByUser = roleRows
                .GroupBy(x => x.UserId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.RoleName).ToList());

            response.data = users.Select(user => new UserWithRolesDto
            {
                UserId = user.Id,
                Email = user.Email,
                Status = user.IsBanned,
                CreateAt = user.DateJoined,
                IsEmailConfirmed = user.EmailConfirmed,
                Roles = rolesByUser.TryGetValue(user.Id, out var roles) ? roles : []
            }).ToList();

            return response;
        }



        public async Task<PagedEntityResponseDto<UserWithRolesDto>> GetUsersByRole(string roleName, int page, int size)
        {
            var response = new PagedEntityResponseDto<UserWithRolesDto>();


            var role = await _applicationContext.Roles.FirstOrDefaultAsync(r => r.Name == roleName);
            if (role == null)
                throw new NotFoundException($"Role '{roleName}' not found.", roleName);

            // Count users in the role
            var userCount = await _applicationContext.UserRoles
           .Where(ur => ur.RoleId == role.Id)
           .Join(_applicationContext.Users.Where(u => !u.IsDeleted),
                 ur => ur.UserId,
                 u => u.Id,
                 (ur, u) => ur)
           .CountAsync();


            var paginator = PaginationService.GetPaginationMetadata(page, size, userCount);

            // Populate response metadata
            response.PageSize = size;
            response.Page = page;
            response.NoRecords = paginator.NoRecords;
            response.TotalRecords = paginator.TotalRecords;
            response.TotalPages = paginator.TotalPages;

            // Get limited users in the role
            var users = await (from ur in _applicationContext.UserRoles
                               join u in _applicationContext.Users on ur.UserId equals u.Id
                               join c in _applicationContext.Companies on u.Id equals c.CompanyId 
                               where ur.RoleId == role.Id
                               select new UserWithRolesDto
                               {
                                   UserId = u.Id,
                                   Email = u.Email,
                                   Status = u.IsBanned,
                                   IsApproved=c.IsApproved,
                                   CompanyName = c.CompanyName,
                                   Roles = new List<string>() { "Company" }
                               })
                    .Skip((page - 1) * size)
                    .Take(size)
                    .ToListAsync();

            response.data = users;
            return response;
        }


        public async Task BanUser(string AccountId, bool status)
        {
            var user = await _userManager.FindByIdAsync(AccountId);

            if (user is null)
                throw new NotFoundException(nameof(user), AccountId);

            user.IsBanned = status;
            var reslt = await _userManager.UpdateAsync(user);
            var errors = new List<string>();
            if (!reslt.Succeeded)
            {
                foreach (var error in reslt.Errors)
                {
                    errors.Add(error.Description);
                }
                throw new BadRequestException(string.Join(",", errors));
            }
        }

        public async Task SoftDeleteUserAsync(string accountId)
        {
            var user = await _userManager.FindByIdAsync(accountId);
            if (user is null)
                throw new NotFoundException(nameof(ApplicationUser), accountId);

            user.IsDeleted = true;
            var userUpdateResult = await _userManager.UpdateAsync(user);
            if (!userUpdateResult.Succeeded)
            {
                var errors = string.Join(", ", userUpdateResult.Errors.Select(e => e.Description));
                throw new BadRequestException(errors);
            }

            var companyProfile = await _applicationContext.Companies
                .FirstOrDefaultAsync(cp => cp.CompanyId == accountId);
            if (companyProfile is not null)
            {
                companyProfile.IsDeleted = true;
                _applicationContext.Companies.Update(companyProfile);
                await _applicationContext.SaveChangesAsync();
            }
        }


        public async Task<bool> AdminResetPassword(AdminResetPasswordModel model)
        {

            var user = await _userManager.FindByIdAsync(model.AccountId);
            if (user == null)
            {
                throw new NotFoundException(nameof(ApplicationUser), model.AccountId);
            }
            var removePasswordResult = await _userManager.RemovePasswordAsync(user);
            if (!removePasswordResult.Succeeded)
            {
                throw new BadRequestException("Error removing the existing password");
            }
            var addPasswordResult = await _userManager.AddPasswordAsync(user, model.Password);
            if (!addPasswordResult.Succeeded)
            {
                throw new BadRequestException("Error setting the new password");
            }
            return true;
        }
        public async Task<IEnumerable<RoleCountDto>> GetUserCountsByRoleAsync()
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
            var roles = await db.Roles.AsNoTracking().ToListAsync();

            var countsByRoleId = await (
                from ur in db.UserRoles
                join u in db.Users on ur.UserId equals u.Id
                where !u.IsDeleted
                group ur by ur.RoleId into g
                select new { RoleId = g.Key, Count = g.Count() }
            ).AsNoTracking().ToListAsync();

            var countMap = countsByRoleId.ToDictionary(x => x.RoleId, x => x.Count);

            return roles.Select(role =>
            {
                RoleNameMap.TryGetValue(role.Name, out var nameAr);
                countMap.TryGetValue(role.Id, out var count);
                return new RoleCountDto
                {
                    NameEn = role.Name,
                    NameAr = nameAr ?? "غير معروف",
                    Count = count
                };
            });
        }


        public async Task<bool> ChangePasswordAsync(string userId, string currentPassword, string newPassword)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                throw new NotFoundException(nameof(ApplicationUser), userId);

            var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new BadRequestException(errors);
            }

            return true;
        }






    }
}
