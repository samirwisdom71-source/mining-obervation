using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Helper;

namespace MiningObservatory.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DevHelperController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly PasswordHasher<ApplicationUser> _passwordHasher;

        public DevHelperController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
            _passwordHasher = new PasswordHasher<ApplicationUser>();
        }

        // Temporary endpoint to generate password hash (remove in production)
        [HttpPost("generate-password-hash")]
        public IActionResult GeneratePasswordHash([FromBody] GenerateHashRequest request)
        {
            var dummyUser = new ApplicationUser();
            var passwordHash = _passwordHasher.HashPassword(dummyUser, request.Password);
            
            return Ok(new { 
                password = request.Password,
                hash = passwordHash 
            });
        }

        // Temporary endpoint to set admin password directly (remove in production)
        [HttpPost("set-admin-password")]
        public async Task<IActionResult> SetAdminPassword([FromBody] SetPasswordRequest request)
        {
            var user = await _userManager.FindByEmailAsync(DataSeeder.DefaultAdminEmail);
            if (user == null)
            {
                return NotFound(new { error = "Admin user not found" });
            }

            // Remove old password
            var removeResult = await _userManager.RemovePasswordAsync(user);
            if (!removeResult.Succeeded)
            {
                return BadRequest(new { error = "Failed to remove old password", errors = removeResult.Errors });
            }

            // Add new password
            var addResult = await _userManager.AddPasswordAsync(user, request.Password);
            if (!addResult.Succeeded)
            {
                return BadRequest(new { error = "Failed to set new password", errors = addResult.Errors });
            }

            return Ok(new { message = "Password set successfully", email = user.Email });
        }
    }

    public class GenerateHashRequest
    {
        public string Password { get; set; }
    }

    public class SetPasswordRequest
    {
        public string Password { get; set; }
    }
}
