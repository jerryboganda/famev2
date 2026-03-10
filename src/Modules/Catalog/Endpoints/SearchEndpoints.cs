using FAME.Infrastructure.Search;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FAME.Modules.Catalog.Endpoints;

public static class SearchEndpoints
{
    public static void MapSearchEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/search").WithTags("Search");

        // GET /api/search?q=...&type=courses|exams&limit=20&offset=0
        group.MapGet("/", async (
            string q,
            string? type,
            int? limit,
            int? offset,
            ISearchService searchService) =>
        {
            if (string.IsNullOrWhiteSpace(q) || q.Length < 2)
            {
                return Results.BadRequest(new { message = "Query must be at least 2 characters." });
            }

            var options = new FameSearchOptions
            {
                Limit = Math.Clamp(limit ?? 10, 1, 50),
                Offset = Math.Max(offset ?? 0, 0)
            };

            var searchType = type?.ToLowerInvariant();

            if (searchType is null or "all")
            {
                // Search across both indexes in parallel
                var coursesTask = searchService.SearchAsync<CourseHitDto>("courses", q, options);
                var questionsTask = searchService.SearchAsync<QuestionHitDto>("questions", q, options);

                await Task.WhenAll(coursesTask, questionsTask);

                var courses = coursesTask.Result;
                var questions = questionsTask.Result;

                return Results.Ok(new UnifiedSearchResponse(
                    q,
                    courses.Hits.Select(c => new SearchResultItem(
                        c.Id.ToString(), "course", c.Title, c.Description, $"/courses/{c.Slug}")).ToList(),
                    questions.Hits.Select(qh => new SearchResultItem(
                        qh.Id.ToString(), "question", Truncate(qh.Text, 120), qh.Explanation, null)).ToList(),
                    courses.EstimatedTotalHits + questions.EstimatedTotalHits,
                    courses.ProcessingTimeMs + questions.ProcessingTimeMs));
            }

            if (searchType is "courses")
            {
                var result = await searchService.SearchAsync<CourseHitDto>("courses", q, options);
                return Results.Ok(new TypedSearchResponse<CourseHitDto>(q, result.Hits, result.EstimatedTotalHits, result.ProcessingTimeMs));
            }

            if (searchType is "questions")
            {
                var result = await searchService.SearchAsync<QuestionHitDto>("questions", q, options);
                return Results.Ok(new TypedSearchResponse<QuestionHitDto>(q, result.Hits, result.EstimatedTotalHits, result.ProcessingTimeMs));
            }

            return Results.BadRequest(new { message = $"Unknown search type '{type}'. Use 'courses', 'questions', or 'all'." });
        })
        .WithName("Search")
        .WithSummary("Full-text search across courses and questions")
        .Produces(200)
        .Produces(400);
    }

    private static string? Truncate(string? text, int maxLength) =>
        text?.Length > maxLength ? string.Concat(text.AsSpan(0, maxLength), "...") : text;

    // DTOs for deserializing search index documents
    public sealed record CourseHitDto
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public string? Description { get; init; }
        public string Slug { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
    }

    public sealed record QuestionHitDto
    {
        public Guid Id { get; init; }
        public string Text { get; init; } = string.Empty;
        public string? Explanation { get; init; }
    }

    // Response models
    public sealed record SearchResultItem(string Id, string Type, string? Title, string? Description, string? Url);
    public sealed record UnifiedSearchResponse(string Query, IReadOnlyList<SearchResultItem> Courses, IReadOnlyList<SearchResultItem> Questions, int TotalHits, long ProcessingTimeMs);
    public sealed record TypedSearchResponse<T>(string Query, IReadOnlyList<T> Hits, int TotalHits, long ProcessingTimeMs) where T : class;
}
