using Microsoft.AspNetCore.Mvc;
using MiningObservatory.BLL.DTOs.Recommendation;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.Web.ViewModels.Public;

namespace MiningObservatory.Web.Areas.Public.Controllers;

[Area("Public")]
public class InquiryController : Controller
{
    private readonly IRecommendationService _recommendationService;

    public InquiryController(IRecommendationService recommendationService)
    {
        _recommendationService = recommendationService;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(RecommendationFormViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
        {
            TempData["InquiryError"] = true;
            return RedirectToLocal(returnUrl ?? "/");
        }

        await _recommendationService.AddRecommendationAsync(new RecommendationDto
        {
            Title = model.Title,
            Description = model.Description,
            Email = model.Email
        });

        TempData["InquirySuccess"] = true;
        return RedirectToLocal(returnUrl ?? "/");
    }

    private IActionResult RedirectToLocal(string url)
    {
        if (Url.IsLocalUrl(url))
            return Redirect(url);
        return RedirectToAction("Index", "Home", new { area = "Public" });
    }
}
