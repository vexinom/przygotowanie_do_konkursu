namespace Backend.DTOs;

public class ProblemSetDto
{
    public required Guid Id { get; set; }

    public required string Name { get; set; }
    public string? Description { get; set; }

}