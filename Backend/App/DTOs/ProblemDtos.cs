using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs;

public class CreateProblemDto
{
    [Required]
    public required string Content { get; set; }

    [Required]
    [MinLength(2, ErrorMessage = "At least two answers must be added.")]
    public required List<CreateAnswerDto> Answers { get; set; }

    [Required]
    public required List<Guid> ProblemSetIds { get; set; } = new();
}

public class UpdateProblemDto
{
    [Required]
    public required string Content { get; set; }

    [Required]
    [MinLength(2, ErrorMessage = "At least two answers must be added.")]
    public required List<UpdateAnswerDto> Answers { get; set; }

    [Required]
    public required List<Guid> ProblemSetIds { get; set; } = new();
}

public class ProblemDto
{
    public required Guid Id { get; set; }
    public required string Content { get; set; }
    public required List<AnswerDto> Answers { get; set; }
    public required List<Guid> ProblemSetIds { get; set; } = new();
    public Guid? OwnerId { get; set; }
}

public class ProblemSummaryDto
{
    public Guid Id { get; set; }
    public string Content { get; set; } = null!;
    public int AnswersCount { get; set; }
    public List<Guid> ProblemSetIds { get; set; } = new();
}

// TODO: rozszerzyć filtry o rozwiązane/nierozwiązane na podstawie wpisów z historii
public class ProblemFilterDto
{
    public bool? OwnedByMe { get; set; }
    public Guid? ProblemSetId { get; set; }
    public string? Search { get; set; }
}
