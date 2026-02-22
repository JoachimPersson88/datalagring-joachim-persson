using EducationForEvery1.Application.Enrollments;

namespace EducationForEvery1.Endpoints;

public static class EnrollmentEndpoints
{
    public static void MapEnrollmentEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/enrollments", async (
            EnrollStudent useCase,
            EnrollmentCreateDto dto,
            CancellationToken ct) =>
        {
            var result = await useCase.HandleAsync(
                new EnrollStudentRequest(dto.StudentId, dto.CourseInstanceId),
                ct);

            // Översätt Application-resultat till HTTP
            return result.StatusCode switch
            {
                201 => Results.Created($"/enrollments/{result.Enrollment!.Id}", result.Enrollment),
                400 => Results.BadRequest(result.Error),
                409 => Results.Conflict(result.Error),
                _ => Results.StatusCode(500)
            };
        });
    }

    public record EnrollmentCreateDto(int StudentId, int CourseInstanceId);
}