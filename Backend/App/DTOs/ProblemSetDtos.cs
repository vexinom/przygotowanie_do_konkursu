using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs;

public class ProblemSetFilterDto
{
    public bool? OwnedByMe { get; set; }
    public bool? PublicOnly { get; set; }
    public string? Search { get; set; }
}

public class CreateProblemSetDto
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public List<Guid> ProblemIds { get; set; } = [];
    
}

public class UpdateProblemSetDto : CreateProblemSetDto;

public class ProblemSetDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? OwnerId { get; set; }
    public List<Guid> ProblemIds { get; set; } = [];
}

