using Microsoft.AspNetCore.Identity;

namespace Backend.Models;
public class AppUser : IdentityUser<Guid>
{
    public ICollection<Group> Groups { get; set; } = new List<Group>();
}