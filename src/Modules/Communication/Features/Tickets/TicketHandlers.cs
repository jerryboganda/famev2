using FAME.Infrastructure.Persistence;
using FAME.Modules.Communication.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using static FAME.Modules.Communication.Features.Tickets.TicketMapper;

namespace FAME.Modules.Communication.Features.Tickets;

// ── Queries ────────────────────────────────────────────────

public sealed record ListMyTicketsQuery(Guid StudentId) : IRequest<List<TicketListItemDto>>;

public sealed record ListAllTicketsQuery(string? Status, int PageSize, int Skip)
    : IRequest<List<TicketListItemDto>>;

public sealed record GetTicketQuery(Guid Id) : IRequest<Result<TicketDetailDto>>;

// ── Commands ───────────────────────────────────────────────

public sealed record CreateTicketCommand(Guid StudentId, CreateTicketRequest Request)
    : IRequest<Result<TicketDetailDto>>;

public sealed record ReplyTicketCommand(Guid TicketId, Guid SenderId, string Body, bool IsStaff)
    : IRequest<Result<TicketDetailDto>>;

public sealed record AssignTicketCommand(Guid TicketId, Guid StaffId) : IRequest<Result<TicketDetailDto>>;
public sealed record ResolveTicketCommand(Guid Id) : IRequest<Result<TicketDetailDto>>;
public sealed record CloseTicketCommand(Guid Id) : IRequest<Result<TicketDetailDto>>;
public sealed record ReopenTicketCommand(Guid Id) : IRequest<Result<TicketDetailDto>>;

// ── Handlers ───────────────────────────────────────────────

internal sealed class ListMyTicketsHandler(ApplicationDbContext db)
    : IRequestHandler<ListMyTicketsQuery, List<TicketListItemDto>>
{
    public async Task<List<TicketListItemDto>> Handle(
        ListMyTicketsQuery request, CancellationToken ct)
    {
        return await db.Set<SupportTicket>()
            .AsNoTracking()
            .Where(t => t.StudentId == request.StudentId)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TicketListItemDto(
                t.Id, t.Subject, t.Status.ToString(), t.Priority.ToString(),
                t.Category.ToString(), t.StudentId, t.AssignedToId,
                t.Messages.Count, t.CreatedAt))
            .ToListAsync(ct);
    }
}

internal sealed class ListAllTicketsHandler(ApplicationDbContext db)
    : IRequestHandler<ListAllTicketsQuery, List<TicketListItemDto>>
{
    public async Task<List<TicketListItemDto>> Handle(
        ListAllTicketsQuery request, CancellationToken ct)
    {
        var query = db.Set<SupportTicket>().AsNoTracking();

        if (!string.IsNullOrEmpty(request.Status) &&
            Enum.TryParse<TicketStatus>(request.Status, true, out var status))
        {
            query = query.Where(t => t.Status == status);
        }

        return await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip(request.Skip)
            .Take(request.PageSize)
            .Select(t => new TicketListItemDto(
                t.Id, t.Subject, t.Status.ToString(), t.Priority.ToString(),
                t.Category.ToString(), t.StudentId, t.AssignedToId,
                t.Messages.Count, t.CreatedAt))
            .ToListAsync(ct);
    }
}

internal sealed class GetTicketHandler(ApplicationDbContext db)
    : IRequestHandler<GetTicketQuery, Result<TicketDetailDto>>
{
    public async Task<Result<TicketDetailDto>> Handle(
        GetTicketQuery request, CancellationToken ct)
    {
        var ticket = await db.Set<SupportTicket>()
            .AsNoTracking()
            .Include(t => t.Messages.OrderBy(m => m.SentAt))
            .FirstOrDefaultAsync(t => t.Id == request.Id, ct);

        if (ticket is null)
            return Result<TicketDetailDto>.Failure(Error.NotFound("SupportTicket", request.Id));

        return Result<TicketDetailDto>.Success(MapToDetail(ticket));
    }
}

internal sealed class CreateTicketHandler(ApplicationDbContext db)
    : IRequestHandler<CreateTicketCommand, Result<TicketDetailDto>>
{
    public async Task<Result<TicketDetailDto>> Handle(
        CreateTicketCommand request, CancellationToken ct)
    {
        if (!Enum.TryParse<TicketCategory>(request.Request.Category, true, out var category))
            return Result<TicketDetailDto>.Failure(Error.Validation("Invalid category."));

        if (!Enum.TryParse<TicketPriority>(request.Request.Priority, true, out var priority))
            return Result<TicketDetailDto>.Failure(Error.Validation("Invalid priority."));

        var ticket = SupportTicket.Create(
            request.StudentId,
            request.Request.Subject,
            category,
            priority,
            request.Request.Message);

        db.Set<SupportTicket>().Add(ticket);
        await db.SaveChangesAsync(ct);

        return Result<TicketDetailDto>.Success(MapToDetail(ticket));
    }
}

internal sealed class ReplyTicketHandler(ApplicationDbContext db)
    : IRequestHandler<ReplyTicketCommand, Result<TicketDetailDto>>
{
    public async Task<Result<TicketDetailDto>> Handle(
        ReplyTicketCommand request, CancellationToken ct)
    {
        var ticket = await db.Set<SupportTicket>()
            .Include(t => t.Messages)
            .FirstOrDefaultAsync(t => t.Id == request.TicketId, ct);

        if (ticket is null)
            return Result<TicketDetailDto>.Failure(Error.NotFound("SupportTicket", request.TicketId));

        ticket.AddReply(request.SenderId, request.Body, request.IsStaff);
        await db.SaveChangesAsync(ct);

        return Result<TicketDetailDto>.Success(MapToDetail(ticket));
    }
}

internal sealed class AssignTicketHandler(ApplicationDbContext db)
    : IRequestHandler<AssignTicketCommand, Result<TicketDetailDto>>
{
    public async Task<Result<TicketDetailDto>> Handle(
        AssignTicketCommand request, CancellationToken ct)
    {
        var ticket = await db.Set<SupportTicket>()
            .Include(t => t.Messages)
            .FirstOrDefaultAsync(t => t.Id == request.TicketId, ct);

        if (ticket is null)
            return Result<TicketDetailDto>.Failure(Error.NotFound("SupportTicket", request.TicketId));

        ticket.Assign(request.StaffId);
        await db.SaveChangesAsync(ct);

        return Result<TicketDetailDto>.Success(MapToDetail(ticket));
    }
}

internal sealed class ResolveTicketHandler(ApplicationDbContext db)
    : IRequestHandler<ResolveTicketCommand, Result<TicketDetailDto>>
{
    public async Task<Result<TicketDetailDto>> Handle(
        ResolveTicketCommand request, CancellationToken ct)
    {
        var ticket = await db.Set<SupportTicket>()
            .Include(t => t.Messages)
            .FirstOrDefaultAsync(t => t.Id == request.Id, ct);

        if (ticket is null)
            return Result<TicketDetailDto>.Failure(Error.NotFound("SupportTicket", request.Id));

        ticket.Resolve();
        await db.SaveChangesAsync(ct);

        return Result<TicketDetailDto>.Success(MapToDetail(ticket));
    }
}

internal sealed class CloseTicketHandler(ApplicationDbContext db)
    : IRequestHandler<CloseTicketCommand, Result<TicketDetailDto>>
{
    public async Task<Result<TicketDetailDto>> Handle(
        CloseTicketCommand request, CancellationToken ct)
    {
        var ticket = await db.Set<SupportTicket>()
            .Include(t => t.Messages)
            .FirstOrDefaultAsync(t => t.Id == request.Id, ct);

        if (ticket is null)
            return Result<TicketDetailDto>.Failure(Error.NotFound("SupportTicket", request.Id));

        ticket.Close();
        await db.SaveChangesAsync(ct);

        return Result<TicketDetailDto>.Success(MapToDetail(ticket));
    }
}

internal sealed class ReopenTicketHandler(ApplicationDbContext db)
    : IRequestHandler<ReopenTicketCommand, Result<TicketDetailDto>>
{
    public async Task<Result<TicketDetailDto>> Handle(
        ReopenTicketCommand request, CancellationToken ct)
    {
        var ticket = await db.Set<SupportTicket>()
            .Include(t => t.Messages)
            .FirstOrDefaultAsync(t => t.Id == request.Id, ct);

        if (ticket is null)
            return Result<TicketDetailDto>.Failure(Error.NotFound("SupportTicket", request.Id));

        ticket.Reopen();
        await db.SaveChangesAsync(ct);

        return Result<TicketDetailDto>.Success(MapToDetail(ticket));
    }
}

internal static class TicketMapper
{
    public static TicketDetailDto MapToDetail(SupportTicket t) => new(
        t.Id, t.Subject, t.Status.ToString(), t.Priority.ToString(),
        t.Category.ToString(), t.StudentId, t.AssignedToId,
        t.ResolvedAt, t.ClosedAt, t.CreatedAt,
        t.Messages.OrderBy(m => m.SentAt).Select(m => new TicketMessageDto(
            m.Id, m.SenderId, m.Body, m.IsStaff, m.SentAt, m.AttachmentUrl)).ToList());
}
