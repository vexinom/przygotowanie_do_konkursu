using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs;

public class FutureDateAttribute : ValidationAttribute
{
    public FutureDateAttribute() : base("Due date must be in the future") { } // sprawdza czy podana data jest w przyszłości 

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is DateTime date && date.ToUniversalTime() <= DateTime.UtcNow)
            return new ValidationResult(ErrorMessage, [context.MemberName!]);

        return ValidationResult.Success;
    }
}


// =====================================================================================

public class CreateAssignmentDto
{
    [Required, StringLength(200, MinimumLength = 1)]
    public string Title { get; set; } = null!;

    [StringLength(2000)]
    public string? Description { get; set; }

    [Required]
    public Guid ProblemSetId { get; set; }

    [Required, FutureDate]
    public DateTime DueDate { get; set; }
}

public class UpdateAssignmentDto
{
    [Required, StringLength(200, MinimumLength = 1)]
    public string Title { get; set; } = null!;

    [StringLength(2000)]
    public string? Description { get; set; }

    [Required, FutureDate]
    public DateTime DueDate { get; set; }
}

public class AssignmentDto
{
    public Guid Id { get; set; }
    public Guid GroupId { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public Guid ProblemSetId { get; set; }
    public string ProblemSetName { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime DueDate { get; set; }
}

public record AssignmentProgressDto(
    Guid UserId,
    string UserName,
    int TotalProblems,
    int SolvedProblems,
    int SolvedLate,
    DateTime? CompletedAt,
    bool IsOverdue)
{
    public int SolvedOnTime => SolvedProblems - SolvedLate;
    public bool IsCompleted => CompletedAt.HasValue;
    public bool CompletedLate => IsCompleted && SolvedLate > 0;
}


public class AssignmentReminderDto
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public string GroupName { get; set; } = null!;
    public DateTime DueDate { get; set; }
    public int TotalProblems { get; set; }
    public int SolvedProblems { get; set; }
    public int RemainingProblems => Math.Max(0, TotalProblems - SolvedProblems);
}