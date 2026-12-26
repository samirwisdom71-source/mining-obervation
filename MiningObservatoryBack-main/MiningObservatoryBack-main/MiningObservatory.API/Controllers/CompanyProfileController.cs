using Algolia.Search.Models.Search;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using MiningObservatory.API.notifications;
using MiningObservatory.BLL.DTOs.Company;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.BLL.Response;
using MiningObservatory.BLL.Services;
using MiningObservatory.DAL.Data;
using MiningObservatory.DAL.Entities;
using System.Security.Claims;


namespace MiningObservatory.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyProfileController : ControllerBase
    {
        public CompanyProfileController(
            IHubContext<AppHub> hubContext,
            ApplicationContext context, 
            ICompanyProfileService 
            companyProfileService, 
            UserManager<ApplicationUser> userManager,
            NotificationService notificationService
            )
        {
            _hubContext = hubContext;
            _context = context;
            _companyProfileService = companyProfileService;
            _userManager = userManager;
            _notificationService = notificationService;
        }

        public IHubContext<AppHub> _hubContext { get; }
        public ApplicationContext _context { get; }
        public ICompanyProfileService _companyProfileService { get; }
        public UserManager<ApplicationUser> _userManager { get; }
        public NotificationService _notificationService { get; }

        [HttpGet("{CompanyId}")]
        public async Task<ActionResult<ApiResponse<CompanyProfileDto>>> GetCompanyProfile(int CompanyId)
        {
            var rslt = await _companyProfileService.GetCompanyProfileAsync(CompanyId);
            return Ok(rslt);
        }

        [HttpPut("{CompanyId}")]
        public async Task<ActionResult> SuperUpdateCompanyProfile(SuperUpdateCompanyProfileRequest updateCompanyProfileRequest, int CompanyId)
        {
         
            var user = await _userManager.FindByIdAsync(User.FindFirst("uid")?.Value);
           
            await _companyProfileService.SuperUpdateCompanyProfileAsync(CompanyId, updateCompanyProfileRequest);

            var isAdmin = await _userManager.IsInRoleAsync(user,"Admin") || await _userManager.IsInRoleAsync(user, "AccountManager");

            if (!isAdmin)
            {
                var title = "تحديث ملف شركة";
                var message = $"قام المستخدم {user.UserName} بتحديث ملف الشركة وتحتاج للمراجعة.";
                var type = "CompanyProfileUpdate";
                var actionUrl = $"/admin/company-review/{CompanyId}";
                var timestamp = DateTime.UtcNow;

                // إرسال إشعار عبر SignalR بنفس هيكل الكيان Notification
                await _hubContext.Clients.Group("AdminsOnly").SendAsync("ReceiveNotification", new
                {
                    Title = title,
                    Message = message,
                    SenderUserId = user.Id,
                    CreatedAt = timestamp,
                    ActionUrl = actionUrl,
                    Type = type,
                    IsRead = false // لتطابق الهيكل مع UserNotification
                });

                // حفظ الإشعار في قاعدة البيانات
                var adminUsers = await _userManager.GetUsersInRoleAsync("admin");
                var accountManagers = await _userManager.GetUsersInRoleAsync("accountManager");

                var recipients = adminUsers
                    .Concat(accountManagers)
                    .Select(u => u.Id)
                    .Distinct()
                    .ToList();

                await _notificationService.SendNotificationToUsersAsync(
                    title,
                    message,
                    type,
                    actionUrl,
                    user.Id,
                    recipients);
            }


            return Ok();
        }

        [HttpDelete("{CompanyId}")]
        public async Task<ActionResult> DeleteCompany(string CompanyId)
        {
            // 1. Find the user
            var user = await _userManager.FindByIdAsync(CompanyId);
            if (user == null)
            {
                return NotFound(new { message = "User not found." });
            }

            // 2. Set IsDeleted = true for the user
            user.IsDeleted = true;
            var userUpdateResult = await _userManager.UpdateAsync(user);

            if (!userUpdateResult.Succeeded)
            {
                return BadRequest(new
                {
                    message = "Failed to soft-delete user.",
                    errors = userUpdateResult.Errors.Select(e => e.Description)
                });
            }

            // 3. Find the company profile
            var companyProfile = await _context.Companies
                .FirstOrDefaultAsync(cp => cp.CompanyId == CompanyId);

            // 4. Soft delete company and its products (optional)
            if (companyProfile != null)
            {
                companyProfile.IsDeleted = true;
                _context.Companies.Update(companyProfile); // Mark as modified
                await _context.SaveChangesAsync();
            }

            return Ok(new { message = "User and associated company profile soft-deleted successfully." });
        }


        [HttpGet("CompanyAccount/{CompanyUserId}")]
        public async Task<ActionResult<ApiResponse<CompanyProfileDto>>> GetCompanyProfileByUserId(string CompanyUserId)
        {
            var rslt = await _companyProfileService.GetCompanyProfileByCompanyIdAsync(CompanyUserId);
            return Ok(rslt);
        }

        [HttpGet("CompanyAccountUI/{CompanyUserId}")]
        public async Task<ActionResult<ApiResponse<CompanyProductDTOUI>>> GetCompanyProfileByUserIdUI(string CompanyUserId)
        {
            var rslt = await _companyProfileService.GetCompanyProfileByCompanyIdAsyncUI(CompanyUserId);
            return Ok(rslt);
        }

        [HttpGet("GetPagedCompanyProfiles")]
        public async Task<IActionResult> GetPagedCompanyProfiles(int pageNumber = 1, int pageSize = 10)
        {
            var comapanyProfile = await _companyProfileService.GetPagedCompanyProfileAsync(pageNumber, pageSize);
            return Ok(new { data = comapanyProfile.data, PageSize = comapanyProfile.PageSize, TotalPages = comapanyProfile.TotalPages, TotalRecords = comapanyProfile.TotalRecords, Page = comapanyProfile.Page });

        }

        [HttpGet("GetPagedApprovedCompanyProfiles")]
        public async Task<IActionResult> GetPagedApprovedCompanyProfiles(int pageNumber = 1, int pageSize = 10)
        {
            var comapanyProfile = await _companyProfileService.GetPagedApprovedCompanyProfileAsync(pageNumber, pageSize);
            return Ok(new { data = comapanyProfile.data, PageSize = comapanyProfile.PageSize, TotalPages = comapanyProfile.TotalPages, TotalRecords = comapanyProfile.TotalRecords, Page = comapanyProfile.Page });
        }


        [HttpPut("ToggleCompanyVisibility")]
        public async Task<IActionResult> ToggleCompanyVisibility(string id, bool status)
        {
            await _companyProfileService.ToggleCompanyVisibility(id, status);
            return Ok();
        }
    }
}
