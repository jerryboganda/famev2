using FAME.Infrastructure.Persistence;
using FAME.Modules.Catalog.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FAME.Modules.Catalog.Features.Sections;

// ─── Create Section ─────────────────────────────────────────

public sealed record CreateSectionCommand(Guid CourseId, CreateSectionRequest Data) : IRequest<Result<SectionDto>>;

public sealed class CreateSectionHandler(ApplicationDbContext db)
    : IRequestHandler<CreateSectionCommand, Result<SectionDto>>
{
    public async Task<Result<SectionDto>> Handle(
        CreateSectionCommand request, CancellationToken cancellationToken)
    {
        var courseExists = await db.Set<Course>()
            .AnyAsync(c => c.Id == request.CourseId, cancellationToken);

        if (!courseExists)
        {
            return Error.NotFound(nameof(Course), request.CourseId);
        }

        var section = Section.Create(
            request.Data.Title,
            request.CourseId,
            request.Data.Description,
            request.Data.SortOrder);

        db.Set<Section>().Add(section);
        await db.SaveChangesAsync(cancellationToken);

        return new SectionDto(
            section.Id,
            section.Title,
            section.Description,
            section.SortOrder,
            section.IsPublished,
            []);
    }
}

// ─── Update Section ─────────────────────────────────────────

public sealed record UpdateSectionCommand(Guid CourseId, Guid SectionId, UpdateSectionRequest Data) : IRequest<Result<MessageResponse>>;

public sealed class UpdateSectionHandler(ApplicationDbContext db)
    : IRequestHandler<UpdateSectionCommand, Result<MessageResponse>>
{
    public async Task<Result<MessageResponse>> Handle(
        UpdateSectionCommand request, CancellationToken cancellationToken)
    {
        var section = await db.Set<Section>()
            .FirstOrDefaultAsync(s => s.Id == request.SectionId && s.CourseId == request.CourseId, cancellationToken);

        if (section is null)
        {
            return Error.NotFound(nameof(Section), request.SectionId);
        }

        section.Update(
            request.Data.Title,
            request.Data.Description,
            request.Data.SortOrder,
            request.Data.IsPublished);

        await db.SaveChangesAsync(cancellationToken);

        return new MessageResponse("Section updated successfully.");
    }
}

// ─── Delete Section ─────────────────────────────────────────

public sealed record DeleteSectionCommand(Guid CourseId, Guid SectionId) : IRequest<Result>;

public sealed class DeleteSectionHandler(ApplicationDbContext db)
    : IRequestHandler<DeleteSectionCommand, Result>
{
    public async Task<Result> Handle(
        DeleteSectionCommand request, CancellationToken cancellationToken)
    {
        var section = await db.Set<Section>()
            .FirstOrDefaultAsync(s => s.Id == request.SectionId && s.CourseId == request.CourseId, cancellationToken);

        if (section is null)
        {
            return Error.NotFound(nameof(Section), request.SectionId);
        }

        db.Set<Section>().Remove(section); // Cascade deletes lectures + resources
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
