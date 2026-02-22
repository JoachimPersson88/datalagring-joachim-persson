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


    }

    public record CourseInstanceCreateDto(
        int CourseId,
        string StartDate,
        string EndDate,
        string Location,
        int Capacity);
}