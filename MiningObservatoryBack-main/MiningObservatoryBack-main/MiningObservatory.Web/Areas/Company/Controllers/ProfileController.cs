using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiningObservatory.Web.Infrastructure;

namespace MiningObservatory.Web.Areas.Company.Controllers;

[Area("Company")]
[Authorize(Policy = AuthPolicies.CompanyProfile)]
public class ProfileController : Controller
{
    public IActionResult Edit(int? id) =>
        Redirect("/portal/company-self-profile");
}
