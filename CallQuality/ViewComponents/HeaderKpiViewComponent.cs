using CallQuality.Core.DataAccess.CallQualityDataAccess.CQ;
using CallQuality.Core.Helpers;
using CallQuality.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace CallQuality.ViewComponents;

public sealed class HeaderKpiViewComponent(
    ICallQualityDataAccess dataAccess,
    IUserSession userSession,
    ILogger<HeaderKpiViewComponent> logger) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(
        string username, bool includeReassessments)
    {
        if (userSession.GetCurrentUserId() is not Guid userId || string.IsNullOrWhiteSpace(username))
        {
            return Content(string.Empty);
        }

        try
        {
            var now = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(2));
            var dayStart = new DateTimeOffset(now.Date, now.Offset);
            var counts = await dataAccess.GetHourlyKpiCountsAsync(
                username, userId, dayStart, now, includeReassessments, HttpContext.RequestAborted);
            return View(new HeaderKpiViewModel(counts, includeReassessments));
        }
        catch (SqlException ex)
        {
            logger.LogWarning(ex, "Could not load the hourly KPI tracker");
            return Content(string.Empty);
        }
    }
}
