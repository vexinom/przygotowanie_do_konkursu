namespace Backend.Models;

public class Problem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Content { get; set;} = string.Empty;
    public bool IsDeleted { get; set; } = false;
    
    public ICollection<ProblemSet> ProblemSets { get; set; } = new List<ProblemSet>();
    public Guid? OwnerId { get; set; }
    public AppUser? Owner { get; set; }

    
    public ICollection<Answer> Answers { get; set; } = new List<Answer>();
}