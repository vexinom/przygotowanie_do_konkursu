using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs;

public class CreateGroupDto
{
    [Required]
    public string Name { get; set; } = null!;
}

public class GroupMemberDto
{
    public Guid Id { get; set; }
    public string UserName { get; set; } = null!;
}

public class GroupDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public Guid OwnerId { get; set; }
    public int MemberCount { get; set; }
}

public class GroupDetailsDto : GroupDto
{
    public List<GroupMemberDto> Members { get; set; } = [];
}