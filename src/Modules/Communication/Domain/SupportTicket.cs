using FAME.SharedKernel.Domain;

namespace FAME.Modules.Communication.Domain;

public enum TicketStatus
{
    Open,
    InProgress,
    WaitingOnStudent,
    Resolved,
    Closed
}

public enum TicketPriority
{
    Low,
    Normal,
    High,
    Urgent
}

public enum TicketCategory
{
    General,
    Technical,
    Billing,
    Content,
    Account,
    Exam,
    Course
}

/// <summary>
/// Student support ticket, handled by support agents and admins.
/// </summary>
public sealed class SupportTicket : AuditableEntity
{
    public Guid StudentId { get; private set; }
    public string Subject { get; private set; } = string.Empty;
    public TicketStatus Status { get; private set; }
    public TicketPriority Priority { get; private set; }
    public TicketCategory Category { get; private set; }

    /// <summary>Support agent / admin assigned to this ticket.</summary>
    public Guid? AssignedToId { get; private set; }
    public DateTime? ResolvedAt { get; private set; }
    public DateTime? ClosedAt { get; private set; }

    private readonly List<TicketMessage> _messages = [];
    public IReadOnlyList<TicketMessage> Messages => _messages.AsReadOnly();

    private SupportTicket() { }

    public static SupportTicket Create(
        Guid studentId, string subject,
        TicketCategory category, TicketPriority priority,
        string initialMessage)
    {
        var ticket = new SupportTicket
        {
            StudentId = studentId,
            Subject = subject,
            Category = category,
            Priority = priority,
            Status = TicketStatus.Open
        };
        ticket._messages.Add(TicketMessage.Create(ticket.Id, studentId, initialMessage, false));
        return ticket;
    }

    public TicketMessage AddReply(Guid senderId, string body, bool isStaff)
    {
        var message = TicketMessage.Create(Id, senderId, body, isStaff);
        _messages.Add(message);

        if (isStaff)
            Status = TicketStatus.WaitingOnStudent;
        else if (Status == TicketStatus.WaitingOnStudent)
            Status = TicketStatus.InProgress;

        return message;
    }

    public void Assign(Guid staffId)
    {
        AssignedToId = staffId;
        if (Status == TicketStatus.Open)
            Status = TicketStatus.InProgress;
    }

    public void Resolve()
    {
        Status = TicketStatus.Resolved;
        ResolvedAt = DateTime.UtcNow;
    }

    public void Close()
    {
        Status = TicketStatus.Closed;
        ClosedAt = DateTime.UtcNow;
    }

    public void Reopen()
    {
        Status = TicketStatus.Open;
        ResolvedAt = null;
        ClosedAt = null;
    }

    public void SetPriority(TicketPriority priority) => Priority = priority;
}
