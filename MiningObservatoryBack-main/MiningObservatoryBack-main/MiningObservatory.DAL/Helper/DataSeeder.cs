using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiningObservatory.DAL.Data;
using MiningObservatory.DAL.Entities;

namespace MiningObservatory.DAL.Helper;

public static class DataSeeder
{
    public const string DefaultDevPassword = "Admin@123#";

    public const string DefaultAdminEmail = "admin@fnrc.com";
    public const string DataEntryEmail = "dataentry@fnrc.com";
    public const string AccountManagerEmail = "accountmanager@fnrc.com";
    public const string CompanyEmail = "company@fnrc.com";

    public const string AdminRole = "Admin";
    public const string DataEntryRole = "DataEntry";
    public const string AccountManagerRole = "AccountManager";
    public const string CompanyRole = "Company";
    public const string UniversityRole = "University";
    public const string CRURole = "CRU";

    public const string UniversityEmail = "university@fnrc.com";
    public const string CRUEmail = "cru@fnrc.com";

    private static readonly string[] AllRoles =
    [
        AdminRole,
        DataEntryRole,
        AccountManagerRole,
        CompanyRole,
        UniversityRole,
        CRURole
    ];

    /// <summary>Ensures Identity roles exist (safe for all environments).</summary>
    public static async Task EnsureRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in AllRoles)
            await EnsureRoleExistsAsync(roleManager, role);
    }

    /// <summary>Seeds all dev roles and test users (Development only).</summary>
    public static async Task EnsureDevelopmentUsersAsync(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ApplicationContext db,
        bool resetPassword = false)
    {
        await EnsureRolesAsync(roleManager);

        await EnsureUserInRoleAsync(userManager, DefaultAdminEmail, AdminRole, resetPassword);
        await EnsureUserInRoleAsync(userManager, DataEntryEmail, DataEntryRole, resetPassword);
        await EnsureUserInRoleAsync(userManager, AccountManagerEmail, AccountManagerRole, resetPassword);
        await EnsureUserInRoleAsync(userManager, UniversityEmail, UniversityRole, resetPassword);
        await EnsureUserInRoleAsync(userManager, CRUEmail, CRURole, resetPassword);

        var companyUser = await EnsureUserInRoleAsync(userManager, CompanyEmail, CompanyRole, resetPassword);
        await EnsureCompanyProfileAsync(db, companyUser.Id, "شركة تجريبية للمراجعة");
    }

    /// <summary>Backward-compatible entry point (admin only).</summary>
    public static async Task EnsureAdminUserAsync(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        bool resetPassword = false)
    {
        await EnsureRoleExistsAsync(roleManager, AdminRole);
        await EnsureUserInRoleAsync(userManager, DefaultAdminEmail, AdminRole, resetPassword);
    }

    private static async Task EnsureRoleExistsAsync(RoleManager<IdentityRole> roleManager, string roleName)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
            await roleManager.CreateAsync(new IdentityRole(roleName));
    }

    private static async Task<ApplicationUser> EnsureUserInRoleAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string roleName,
        bool resetPassword)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                IsBanned = false,
                IsDeleted = false,
                ProfileImageUrl = string.Empty,
                DateJoined = DateTime.UtcNow
            };

            var createResult = await userManager.CreateAsync(user, DefaultDevPassword);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Failed to create user '{email}': " +
                    string.Join("; ", createResult.Errors.Select(e => e.Description)));
            }

            await userManager.AddToRoleAsync(user, roleName);
            return user;
        }

        if (!await userManager.IsInRoleAsync(user, roleName))
            await userManager.AddToRoleAsync(user, roleName);

        if (!user.EmailConfirmed)
        {
            user.EmailConfirmed = true;
            await userManager.UpdateAsync(user);
        }

        if (user.IsBanned)
        {
            user.IsBanned = false;
            await userManager.UpdateAsync(user);
        }

        if (user.IsDeleted)
        {
            user.IsDeleted = false;
            await userManager.UpdateAsync(user);
        }

        if (resetPassword && !await userManager.CheckPasswordAsync(user, DefaultDevPassword))
            await ResetPasswordAsync(userManager, user, DefaultDevPassword);

        return user;
    }

    private static async Task ResetPasswordAsync(
        UserManager<ApplicationUser> userManager,
        ApplicationUser user,
        string password)
    {
        var removeResult = await userManager.RemovePasswordAsync(user);
        if (!removeResult.Succeeded)
        {
            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var resetResult = await userManager.ResetPasswordAsync(user, token, password);
            if (!resetResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Failed to reset password for '{user.Email}': " +
                    string.Join("; ", resetResult.Errors.Select(e => e.Description)));
            }

            return;
        }

        var addResult = await userManager.AddPasswordAsync(user, password);
        if (!addResult.Succeeded)
        {
            throw new InvalidOperationException(
                $"Failed to set password for '{user.Email}': " +
                string.Join("; ", addResult.Errors.Select(e => e.Description)));
        }
    }

    private static async Task EnsureCompanyProfileAsync(
        ApplicationContext db,
        string companyUserId,
        string companyName)
    {
        var exists = await db.Companies
            .IgnoreQueryFilters()
            .AnyAsync(c => c.CompanyId == companyUserId && !c.IsDeleted);

        if (exists)
            return;

        db.Companies.Add(new CompanyProfile
        {
            CompanyId = companyUserId,
            CompanyName = companyName,
            CompanyDescription = "ملف شركة تجريبي لمراجعة صلاحيات دور Company.",
            CompanyDescriptionEn = "Sample company profile for Company role QA.",
            IsApproved = true,
            IsDeleted = false,
            CreatedDate = DateTime.UtcNow,
            CreatedBy = "DataSeeder",
            Views = 0
        });

        await db.SaveChangesAsync();
    }
}
