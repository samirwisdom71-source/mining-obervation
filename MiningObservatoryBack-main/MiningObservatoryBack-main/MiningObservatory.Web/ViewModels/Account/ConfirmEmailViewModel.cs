using System.ComponentModel.DataAnnotations;

namespace MiningObservatory.Web.ViewModels.Account;

public class ConfirmEmailViewModel
{
    [Required]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Token { get; set; } = string.Empty;

    public bool? Confirmed { get; set; }
    public string? Message { get; set; }
}
