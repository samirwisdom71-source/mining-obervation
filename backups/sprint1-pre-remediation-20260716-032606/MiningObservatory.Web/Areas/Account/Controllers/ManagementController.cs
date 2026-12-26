using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiningObservatory.Web.Infrastructure;

namespace MiningObservatory.Web.Areas.Account.Controllers;

/// <summary>Placeholder for account-management routes (Phase 2 / Blazor).</summary>
[Area("Account")]
[Authorize(Policy = AuthPolicies.AccountManagement)]
public class ManagementController : Controller
{
    public IActionResult Index() => Redirect("/portal/account-management");
}
