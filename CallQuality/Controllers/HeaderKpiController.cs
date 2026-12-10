using CallQuality.Core.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CallQuality.Controllers;

[Authorize]
[Route("HeaderKpi")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class HeaderKpiController(IUserSession userSession) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var roles = await userSession.GetUserRolesAsync();
        var isReassessor = roles.Contains("Reassessor");
        if (roles.Contains("Manager") || (!isReassessor && !roles.Contains("Assessor")))
        {
            return Forbid();
        }

        return ViewComponent("HeaderKpi", new
        {
            username = userSession.GetUserName(),
            includeReassessments = isReassessor
        });
    }
}
