public class RoleRequest
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string RequestedRole { get; set; } = string.Empty;

    public DateTime RequestedAt { get; set; }

    public RoleRequestStatus Status { get; set; }
        = RoleRequestStatus.Pending;
}

public enum RoleRequestStatus
{
    Pending,
    Approved,
    Rejected
}
