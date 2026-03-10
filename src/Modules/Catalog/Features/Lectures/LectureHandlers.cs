using FAME.Infrastructure.Persistence;
using FAME.Modules.Catalog.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FAME.Modules.Catalog.Features.Lectures;

// ─── Create Lecture ─────────────────────────────────────────

public sealed record CreateLectureCommand(Guid SectionId, CreateLectureRequest Data) : IRequest<Result<LectureDto>>;

public sealed class CreateLectureHandler(ApplicationDbContext db)
    : IRequestHandler<CreateLectureCommand, Result<LectureDto>>
{
    public async Task<Result<LectureDto>> Handle(
        CreateLectureCommand request, CancellationToken cancellationToken)
    {
        var sectionExists = await db.Set<Section>()
            .AnyAsync(s => s.Id == request.SectionId, cancellationToken);

        if (!sectionExists)
        {
            return Error.NotFound(nameof(Section), request.SectionId);
        }

        var lecture = Lecture.Create(
            request.Data.Title,
            request.SectionId,
            request.Data.Type,
            request.Data.Description,
            request.Data.VideoUrl,
            request.Data.VideoStreamId,
            request.Data.ContentHtml,
            request.Data.DurationMinutes,
            request.Data.IsFreePreview,
            request.Data.SortOrder);

        db.Set<Lecture>().Add(lecture);
        await db.SaveChangesAsync(cancellationToken);

        return new LectureDto(
            lecture.Id,
            lecture.Title,
            lecture.Description,
            lecture.Type,
            lecture.VideoUrl,
            lecture.DurationMinutes,
            lecture.IsFreePreview,
            lecture.IsPublished,
            lecture.SortOrder,
            []);
    }
}

// ─── Update Lecture ─────────────────────────────────────────

public sealed record UpdateLectureCommand(Guid SectionId, Guid LectureId, UpdateLectureRequest Data) : IRequest<Result<MessageResponse>>;

public sealed class UpdateLectureHandler(ApplicationDbContext db)
    : IRequestHandler<UpdateLectureCommand, Result<MessageResponse>>
{
    public async Task<Result<MessageResponse>> Handle(
        UpdateLectureCommand request, CancellationToken cancellationToken)
    {
        var lecture = await db.Set<Lecture>()
            .FirstOrDefaultAsync(l => l.Id == request.LectureId && l.SectionId == request.SectionId, cancellationToken);

        if (lecture is null)
        {
            return Error.NotFound(nameof(Lecture), request.LectureId);
        }

        lecture.Update(
            request.Data.Title,
            request.Data.Description,
            request.Data.Type,
            request.Data.VideoUrl,
            request.Data.VideoStreamId,
            request.Data.ContentHtml,
            request.Data.DurationMinutes,
            request.Data.IsFreePreview,
            request.Data.IsPublished,
            request.Data.SortOrder);

        await db.SaveChangesAsync(cancellationToken);

        return new MessageResponse("Lecture updated successfully.");
    }
}

// ─── Delete Lecture ─────────────────────────────────────────

public sealed record DeleteLectureCommand(Guid SectionId, Guid LectureId) : IRequest<Result>;

public sealed class DeleteLectureHandler(ApplicationDbContext db)
    : IRequestHandler<DeleteLectureCommand, Result>
{
    public async Task<Result> Handle(
        DeleteLectureCommand request, CancellationToken cancellationToken)
    {
        var lecture = await db.Set<Lecture>()
            .FirstOrDefaultAsync(l => l.Id == request.LectureId && l.SectionId == request.SectionId, cancellationToken);

        if (lecture is null)
        {
            return Error.NotFound(nameof(Lecture), request.LectureId);
        }

        db.Set<Lecture>().Remove(lecture); // Cascade deletes resources
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
