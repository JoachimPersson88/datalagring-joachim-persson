using EducationForEvery1.Application.Abstractions;
using EducationForEvery1.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EducationForEvery1.Application.CourseInstances;

public sealed class CreateCourseInstance
{
    private readonly IEducationDbContext _db;

    public CreateCourseInstance(IEducationDbContext db)
    {
        _db = db;
    }

    public async Task<CreateCourseInstanceResponse> HandleAsync(
        CreateCourseInstanceRequest request,
        CancellationToken ct = default)
    {
        // 1) Kontroll att kursen finns
        var courseExists = await _db.Courses.AnyAsync(c => c.Id == request.CourseId, ct);
        if (!courseExists)
            return CreateCourseInstanceResponse.BadRequest($"CourseId {request.CourseId} finns inte.");

        // 2) Datumvalidering (behåller din enkla string → DateOnly parsing)
        if (!DateOnly.TryParse(request.StartDate, out var start))
            return CreateCourseInstanceResponse.BadRequest("StartDate måste vara i formatet yyyy-MM-dd (ex: 2026-03-01).");

        if (!DateOnly.TryParse(request.EndDate, out var end))
            return CreateCourseInstanceResponse.BadRequest("EndDate måste vara i formatet yyyy-MM-dd (ex: 2026-03-05).");

        // 3) Skapa domänobjekt (kan kasta ArgumentException om data är fel)
        CourseInstance instance;
        try
        {
            instance = new CourseInstance(request.CourseId, start, end, request.Location, request.Capacity);
        }
        catch (ArgumentException ex)
        {
            return CreateCourseInstanceResponse.BadRequest(ex.Message);
        }

        // 4) Spara
        _db.CourseInstances.Add(instance);
        await _db.SaveChangesAsync(ct);

        // 5) Returnera Created
        return CreateCourseInstanceResponse.Created(new CourseInstanceDto(
            instance.Id,
            instance.CourseId,
            instance.StartDate,
            instance.EndDate,
            instance.Location,
            instance.Capacity
        ));
    }
}

public record CreateCourseInstanceRequest(
    int CourseId,
    string StartDate,
    string EndDate,
    string Location,
    int Capacity);

public record CourseInstanceDto(
    int Id,
    int CourseId,
    DateOnly StartDate,
    DateOnly EndDate,
    string Location,
    int Capacity);

public sealed record CreateCourseInstanceResponse(
    bool Success,
    int StatusCode,
    string? Error,
    CourseInstanceDto? CourseInstance)
{
    public static CreateCourseInstanceResponse Created(CourseInstanceDto dto)
        => new(true, 201, null, dto);

    public static CreateCourseInstanceResponse BadRequest(string message)
        => new(false, 400, message, null);
}