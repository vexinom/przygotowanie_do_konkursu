public class PendingRequestDto
{
    public Guid Id { get; set; }
    public Guid? RequesterId { get; set; }
    public string RequestedRole { get; set; } = string.Empty;
}
