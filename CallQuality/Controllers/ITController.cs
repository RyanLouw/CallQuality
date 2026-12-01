using CallQuality.Core.Manager.OperatorAssignmentManager;
using CallQuality.Models;
using CallQuality.Utilities;
using CallQuality.Core.DataAccess.CallQualityDataAccess.CQ;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace CallQuality.Controllers;

[Authorize(Policy = "It")]
[Route("IT")]
public class ITController : Controller
{
    private readonly IOperatorManager _operatorAssignmentManager;

    public ITController(IOperatorManager operatorAssignmentManager)
    {
        _operatorAssignmentManager = operatorAssignmentManager;
    }

    [HttpGet("")]
    [HttpGet("Index")]
    public async Task<IActionResult> Index([FromQuery] string? managerId = null)
    {
        var model = await _operatorAssignmentManager.GetAssignmentAsync(managerId);
        return View(model);
    }

    [HttpGet("DeleteAssessmentList")]
    public async Task<IActionResult> DeleteAssessmentList(
        [FromServices] ICallQualityDataAccess assessments,
        [FromQuery] bool reassessedOnly,
        CancellationToken cancellationToken)
    {
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById("Africa/Johannesburg");
        var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone);
        var rows = await assessments.GetAssessmentAdminListAsync(
            now.AddDays(-30), now, reassessedOnly, cancellationToken);

        ViewData["ReassessedOnly"] = reassessedOnly;
        return PartialView("_DeleteAssessmentList", rows);
    }

    [HttpPost("DeleteAssessment")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> DeleteAssessment(
        [FromServices] ICallQualityDataAccess assessments, [FromForm] int assessmentId,
        CancellationToken cancellationToken) =>
        DeleteAssessmentAsync(assessments, assessmentId, false, cancellationToken);

    [HttpPost("DeleteReassessment")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> DeleteReassessment(
        [FromServices] ICallQualityDataAccess assessments, [FromForm] int assessmentId,
        CancellationToken cancellationToken) =>
        DeleteAssessmentAsync(assessments, assessmentId, true, cancellationToken);

    private async Task<IActionResult> DeleteAssessmentAsync(
        ICallQualityDataAccess assessments, int assessmentId, bool reassessmentOnly,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || assessmentId <= 0)
        {
            return BadRequest();
        }

        if (ClaimsHelpers.GetUserId(User) is not Guid actorId || actorId == Guid.Empty)
        {
            return Forbid();
        }

        var changed = await assessments.DeleteAssessmentAdminAsync(
            assessmentId, actorId, reassessmentOnly, cancellationToken);

        TempData[changed ? "AssessmentDeleteSuccess" : "AssessmentDeleteNotice"] = changed
            ? (reassessmentOnly ? "Reassessment deleted." : "Assessment deleted.")
            : "The record was already removed or is no longer available.";

        return RedirectToAction(nameof(Index), new
        {
            tab = reassessmentOnly ? "delete-reassessment" : "delete-assessment"
        });
    }

    [HttpPost("BulkAssignSecondary")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BulkAssignSecondary([FromBody] BulkSecondaryAssignmentRequest? request)
    {
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById("Africa/Johannesburg");
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone));

        if (request is null || !ModelState.IsValid || request.AssessorId <= 0 || request.SecondaryAssessorId is <= 0 ||
            request.AssessorId == request.SecondaryAssessorId)
        {
            return BadRequest(new { message = "Select a primary assessor and a different secondary assessor." });
        }

        if (request.SecondaryAssessorId.HasValue &&
            (request.StartDate is not DateOnly start || request.EndDate is not DateOnly end ||
             start < today || end < start))
        {
            return BadRequest(new { message = "Choose a start date from today onward and an end date on or after it." });
        }

        if (request.AssignmentRowKeys is not { Length: > 0 } rowKeys || rowKeys.Any(key => key <= 0))
        {
            return BadRequest(new { message = "Select at least one operator." });
        }

        var changed = await _operatorAssignmentManager.BulkUpdateSecondaryAssignmentsAsync(
            request.AssessorId, request.SecondaryAssessorId, rowKeys.Distinct().ToArray(),
            request.SecondaryAssessorId.HasValue ? request.StartDate : null,
            request.SecondaryAssessorId.HasValue ? request.EndDate : null);
        if (changed is not int count)
        {
            return BadRequest(new { message = "An assessor or operator assignment has changed. Refresh the page and select the operators again." });
        }

        TempData["BulkSecondaryMessage"] = count == 0
            ? "No assignments needed updating."
            : $"Updated {count} assignment(s).";
        return Ok(new { changed = count });
    }

    public sealed record BulkSecondaryAssignmentRequest(
        int AssessorId, int? SecondaryAssessorId, DateOnly? StartDate, DateOnly? EndDate, int[]? AssignmentRowKeys);

    [HttpPost("BulkAssign")]
    public async Task<IActionResult> BulkAssign([FromBody] SaveAssignRequestDTO? req)
    {
        if (req is null)
        {
            return BadRequest(new
            {
                success = false,
                message = "Missing request body."
            });
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(new
            {
                success = false,
                message = "Invalid bulk assignment request.",
                errors = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(
                        x => x.Key,
                        x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                    )
            });
        }

        var inserted = await _operatorAssignmentManager.SaveAssignOperatorsAsync(
            req.AssessorId,
            req.OperatorIds);

        return Ok(new
        {
            success = true,
            inserted,
            message = inserted == 0
                ? "Nothing to add (all selected operators were already assigned)."
                : $"Added {inserted} assignment(s)."
        });
    }

    [HttpPost("DeleteAssignment")]
    public async Task<IActionResult> DeleteAssignment([FromBody] DeleteAssignmentRequest? req)
    {
        if (req is null)
        {
            return BadRequest(new
            {
                success = false,
                message = "Invalid request."
            });
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(new
            {
                success = false,
                message = "Invalid delete assignment request.",
                errors = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(
                        x => x.Key,
                        x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                    )
            });
        }

        await _operatorAssignmentManager.DeleteAssignmentAsync(req.RowKey);

        return Ok(new
        {
            success = true,
            message = "Deleted."
        });
    }

    [HttpPost("UpdateSecondaryAssignment")]
    public async Task<IActionResult> UpdateSecondaryAssignment(
        [FromBody] UpdateSecondaryAssignmentRequest? req)
    {
        if (req is null)
        {
            return BadRequest(new
            {
                success = false,
                message = "Invalid request."
            });
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(new
            {
                success = false,
                message = "Invalid secondary assignment request.",
                errors = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(
                        x => x.Key,
                        x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                    )
            });
        }

        await _operatorAssignmentManager.UpdateSecondaryAssignmentAsync(
            req.RowKey,
            req.AssessorIdSecondary,
            req.SecondaryStartDate,
            req.SecondaryEndDate);

        return Ok(new
        {
            success = true,
            message = "Updated."
        });
    }

    [HttpPost("UpdateAssignment")]
    public async Task<IActionResult> UpdateAssignment([FromBody] UpdateAssignmentRequest? request)
    {
        if (request is null)
        {
            return BadRequest(new
            {
                success = false,
                message = "Invalid request."
            });
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(new
            {
                success = false,
                message = "Invalid assignment request.",
                errors = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(
                        x => x.Key,
                        x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                    )
            });
        }

        await _operatorAssignmentManager.UpdateAssignmentAsync(
            request.RowKey,
            request.AssessorId,
            request.AssessorIdSecondary,
            request.SecondaryStartDate,
            request.SecondaryEndDate);

        return Ok(new
        {
            success = true,
            message = "Assignment updated successfully."
        });
    }
}