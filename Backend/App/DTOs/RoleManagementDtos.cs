public class ChangeUserRoleDto
{
    public string NewRole { get; set; } = string.Empty;
}

public class PendingRequestDto
{
    public Guid Id { get; set; }
    public Guid? RequesterId { get; set; }
    public string RequestedRole { get; set; } = string.Empty;
}

public class ProcessRoleRequestDto
{
    public bool Accept { get; set; }
}

public class RequestRoleDto
{
    public string RequestedRole { get; set; } = string.Empty;
}
