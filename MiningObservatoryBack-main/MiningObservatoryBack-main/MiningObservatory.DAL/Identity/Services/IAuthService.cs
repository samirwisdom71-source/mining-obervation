using MiningObservatory.BLL.DTOs.Auth;
using MiningObservatory.DAL.Identity.Models;
using MiningObservatory.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Identity.Services
{
    public interface IAuthService
    {
        Task<AuthModel> RegisterAsync(RegisterModel model, string role);
        Task<AuthModel> GetTokenAsync(TokenRequestModel model);
        Task<string> AddRoleAsync(AddRoleModel model);
        Task BanUser(string AccountId, bool status);
        Task SoftDeleteUserAsync(string accountId);
        public Task<bool> AdminResetPassword(AdminResetPasswordModel model);
        public Task<PagedEntityResponseDto<UserWithRolesDto>> GetUsersByRole(string roleName, int page, int size);

        public Task<PagedEntityResponseDto<UserWithRolesDto>> GetUsersWithRolesPagedAsync(int page, int size);
        Task<IEnumerable<RoleCountDto>> GetUserCountsByRoleAsync();
         Task<bool> ChangePasswordAsync(string userId, string currentPassword, string newPassword);


    }
}
