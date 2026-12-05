using System.Security.Claims;
using Backend.DTOs;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BugReportController : ControllerBase
{
    private readonly BugReportService _bugReportService;

    public BugReportController(BugReportService bugReportService)
    {
        _bugReportService = bugReportService;
    }


    [HttpPost("bug-reports")]
    public async Task<IActionResult> CreateBugReport(
        [FromBody] CreateBugReportDto request)
    {
        var userIdString =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdString, out var userId))
            return Unauthorized();

        var reportId = await _bugReportService.ReportBugAsync(
            userId,
            request.Title,
            request.Description);

        if (reportId == null)
            return NotFound(new
            {
                Message = "User not found."
            });

        return Ok(new
        {
            Id = reportId,
            Message = "Bug report submitted successfully."
        });
    }


    /// ===== ADMIN FUNCTIONS =====


    [Authorize(Roles = Roles.Admin)]
    [HttpGet("bug-reports")]
    public async Task<IActionResult> GetBugReports()
    {
        var reports = await _bugReportService.GetBugReportsAsync();

        return Ok(reports);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPut("bug-reports/{reportId:guid}/status")]
    public async Task<IActionResult> UpdateBugReportStatus(
        Guid reportId,
        [FromBody] UpdateBugReportStatusDto request)
    {
        var result = await _bugReportService.UpdateBugReportStatusAsync(
            reportId,
            request.Status);

        if (!result)
        {
            return BadRequest(new
            {
                Message = "Bug report not found or invalid status."
            });
        }

        return NoContent();
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("bug-reports/{reportId:guid}")]
    public async Task<IActionResult> DeleteBugReport(Guid reportId)
    {
        var result = await _bugReportService.DeleteBugReportAsync(reportId);

        if (!result)
        {
            return NotFound(new
            {
                Message = "Bug report not found."
            });
        }

        return NoContent();
    }
}
