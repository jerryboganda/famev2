namespace FAME.Modules.Admin.Features;

// ── Dashboard DTOs ─────────────────────────────────────────

public sealed record DashboardStatsDto(
    int TotalUsers,
    int TotalCourses,
    int TotalExamTracks,
    int TotalEnrollments,
    int TotalCertificatesIssued,
    int TotalPaymentOrders,
    int TotalSupportTickets,
    int TotalBlogPosts,
    int TotalFaqs);

public sealed record RecentActivityDto(
    string EntityType, string Action,
    string Description, DateTimeOffset Timestamp);

// ── User Management DTOs ───────────────────────────────────

public sealed record UserSummaryDto(
    string Id, string Email, string? UserName,
    bool EmailConfirmed, bool LockoutEnabled,
    DateTimeOffset? LockoutEnd, List<string> Roles);

public sealed record AssignRoleRequest(string UserId, string Role);
public sealed record RemoveRoleRequest(string UserId, string Role);

public sealed record MessageResponse(string Message);
