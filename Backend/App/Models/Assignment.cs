namespace Backend.Models;

public class Assignment
{
    public Guid Id { get; set; }

    public required Guid GroupId { get; set; }
    public Group Group { get; set; } = null!;

    public required Guid ProblemSetId { get; set; }
    public ProblemSet ProblemSet { get; set; } = null!;

    public required string Title { get; set; }
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }
    public required DateTime DueDate { get; set; }
}