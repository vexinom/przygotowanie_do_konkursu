using System.ComponentModel.DataAnnotations;

public class BugReportDto
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string? UserEmail { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public BugReportStatus Status { get; set; }
}

public class CreateBugReportDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(5000, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;
}

public class UpdateBugReportStatusDto
{
    public BugReportStatus Status { get; set; }
}
