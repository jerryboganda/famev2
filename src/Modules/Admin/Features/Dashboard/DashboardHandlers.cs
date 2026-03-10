using FAME.Infrastructure.Persistence;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FAME.Modules.Admin.Features.Dashboard;

// ── Queries ────────────────────────────────────────────────

public sealed record GetDashboardStatsQuery : IRequest<DashboardStatsDto>;

// ── Handlers ───────────────────────────────────────────────

internal sealed class GetDashboardStatsHandler(ApplicationDbContext db)
    : IRequestHandler<GetDashboardStatsQuery, DashboardStatsDto>
{
    public async Task<DashboardStatsDto> Handle(
        GetDashboardStatsQuery request, CancellationToken ct)
    {
        // Cross-module aggregation via raw SQL for counts
        // Each count queries its respective module's table
        var users = await db.Database
            .SqlQueryRaw<int>("SELECT CAST(COUNT(*) AS int) AS [Value] FROM \"AspNetUsers\"")
            .FirstOrDefaultAsync(ct);

        var courses = await SafeCount("courses", ct);
        var examTracks = await SafeCount("exam_tracks", ct);
        var enrollments = await SafeCount("enrollments", ct);
        var certificates = await SafeCount("issued_certificates", ct);
        var payments = await SafeCount("payment_orders", ct);
        var tickets = await SafeCount("support_tickets", ct);
        var blogPosts = await SafeCount("blog_posts", ct);
        var faqs = await SafeCount("faqs", ct);

        return new DashboardStatsDto(
            users, courses, examTracks, enrollments,
            certificates, payments, tickets, blogPosts, faqs);
    }

#pragma warning disable EF1002
    private async Task<int> SafeCount(string table, CancellationToken ct)
    {
        try
        {
            return await db.Database
                .SqlQueryRaw<int>($"SELECT CAST(COUNT(*) AS int) AS \"Value\" FROM \"{table}\"")
                .FirstOrDefaultAsync(ct);
        }
        catch
        {
            // Table may not exist yet if migration hasn't run
            return 0;
        }
    }
}
