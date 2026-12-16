using System.Security.Claims;
using Backend.Extensions;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public class BugReportService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly AppDbContext _context;

    public BugReportService(
        UserManager<AppUser> userManager,
        AppDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    public async Task<Guid?> ReportBugAsync(
        ClaimsPrincipal principal,
        string title,
        string description)
    {
        var userId = principal.GetUserId();

        var user = await _userManager.FindByIdAsync(
            userId.ToString());

        if (user == null)
            return null;

        var report = new BugReport
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = title.Trim(),
            Description = description.Trim(),
            CreatedAt = DateTime.UtcNow,
            Status = BugReportStatus.Pending
        };

        _context.BugReports.Add(report);

        await _context.SaveChangesAsync();

        return report.Id;
    }


    /// =================== ADMIN ZONE =====================


    public async Task<List<BugReportDto>> GetBugReportsAsync()
    {
        return await _context.BugReports
            .Include(r => r.User)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new BugReportDto
            {
                Id = r.Id,
                UserId = r.UserId,
                UserEmail = r.User != null ? r.User.Email : null,
                Title = r.Title,
                Description = r.Description,
                CreatedAt = r.CreatedAt,
                Status = r.Status
            })
            .ToListAsync();
    }

public async Task<bool> UpdateBugReportStatusAsync(
    Guid reportId,
    BugReportStatus status)
{
    if (!Enum.IsDefined(typeof(BugReportStatus), status))
        return false;

    var report = await _context.BugReports
        .FirstOrDefaultAsync(r => r.Id == reportId);

    if (report == null)
        return false;

    report.Status = status;

    await _context.SaveChangesAsync();

    return true;
}

public async Task<bool> DeleteBugReportAsync(Guid reportId)
{
    var report = await _context.BugReports
        .FirstOrDefaultAsync(r => r.Id == reportId);

    if (report == null)
        return false;

    _context.BugReports.Remove(report);

    await _context.SaveChangesAsync();

    return true;
}

}
