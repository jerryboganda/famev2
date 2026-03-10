using FAME.SharedKernel.Domain;

namespace FAME.Modules.Communication.Domain;

/// <summary>
/// Individual message within a support ticket conversation.
/// </summary>
public sealed class TicketMessage : Entity
{
    public Guid TicketId { get; private set; }
    public Guid SenderId { get; private set; }
    public string Body { get; private set; } = string.Empty;
    public bool IsStaff { get; private set; }
    public DateTime SentAt { get; private set; }

    /// <summary>Optional attachment URL.</summary>
    public string? AttachmentUrl { get; private set; }

    internal SupportTicket? Ticket { get; private set; }

    private TicketMessage() { }

    internal static TicketMessage Create(Guid ticketId, Guid senderId, string body, bool isStaff)
    {
        return new TicketMessage
        {
            TicketId = ticketId,
            SenderId = senderId,
            Body = body,
            IsStaff = isStaff,
            SentAt = DateTime.UtcNow
        };
    }
}
