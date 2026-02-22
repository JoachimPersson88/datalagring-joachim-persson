using EducationForEvery1.Application.CourseInstances;

namespace EducationForEvery1.Endpoints;

public static class CourseInstanceEndpoints
{
    public static void MapCourseInstanceEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/course-instances", async (
            CreateCourseInstance useCase,
            CourseInstanceCreateDto dto,
            CancellationToken ct) =>
        {
            var result = await useCase.HandleAsync(new CreateCourseInstanceRequest(
                dto.CourseId,
                dto.StartDate,
                dto.EndDate,
                dto.Location,
                dto.Capacity), ct);

            return result.StatusCode switch
            {
                201 => Results.Created($"/course-instances/{result.CourseInstance!.Id}", result.CourseInstance),
                400 => Results.BadRequest(result.Error),
                _ => Results.StatusCode(500)
            };
        });

        app.MapGet("/course-instances", async (GetCourseInstances useCase, CancellationToken ct) =>
        {
            var items = await useCase.HandleAsync(ct);
            return Results.Ok(items);
        });

        app.MapGet("/course-instances/{id:int}", async (GetCourseInstanceById useCase, int id, CancellationToken ct) =>
        {
            var item = await useCase.HandleAsync(id, ct);
            return item is null ? Results.NotFound() : Results.Ok(item);
        });

        app.MapDelete("/course-instances/{id:int}", async (DeleteCourseInstance useCase, int id, CancellationToken ct) =>
        {
            var ok = await useCase.HandleAsync(id, ct);
            return ok ? Results.NoContent() : Results.NotFound();
        });
    }

    public record CourseInstanceCreateDto(
        int CourseId,
        string StartDate,
        string EndDate,
        string Location,
        int Capacity);
}