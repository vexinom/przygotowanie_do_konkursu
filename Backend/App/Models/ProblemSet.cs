namespace Backend.Models;

public class ProblemSet
{
    public Guid  Id { get; set; } = Guid.NewGuid();
    public bool IsDeleted { get; set; } = false;
    public string Name {get; set;} = string.Empty;
    public string? Description {get; set;} 

    public Guid? OwnerId { get; set; }
    public AppUser? Owner { get; set; }

    public ICollection<Problem> Problems { get; set; } = new List<Problem>();

}