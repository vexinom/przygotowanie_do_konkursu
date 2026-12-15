namespace Backend.Models;

public class Group
{
    public Guid Id { get; set; }

    public required Guid OwnerId { get; set; }
    public AppUser Owner { get; set; } = null!;

    public required string Name { get; set; }

    public List<AppUser> Users { get; set; } = new();
    public ICollection<ProblemSet> ProblemSets { get; set; } = new List<ProblemSet>();
}