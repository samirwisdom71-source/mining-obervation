namespace MiningObservatory.BLL.DTOs.Auth
{
    public class RoleCountDto
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public int Count { get; set; }
    }

    public class ConfirmResetPasswordRequest
    {
        public string Email { get; set; }
        public string Token { get; set; }
        public string NewPassword { get; set; }
    }

    public class ChangePasswordModel
    {
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
    }


}