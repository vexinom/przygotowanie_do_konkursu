using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs;

public class CreateProblemSetDto
{
    [Required]
    public required string Name { get; set; } 
    public string? Description { get; set; }
}