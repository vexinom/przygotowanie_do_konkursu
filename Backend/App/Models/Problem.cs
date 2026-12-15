namespace Backend.Models;

public class Problem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Content { get; set;} = string.Empty;
    public bool IsDeleted { get; set; } = false;
    
    
    public Guid? ProblemSetId { get; set; }
    public ProblemSet? ProblemSet { get; set; }

    
    public ICollection<Answer> Answers { get; set; } = new List<Answer>();
}