using EducationForEvery1.Application.Enrollments;
using EducationForEvery1.Domain.Entities;
using EducationForEvery1.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EducationForEvery1.Endpoints;

public static class EnrollmentEndpoints
{
    public static void MapEnrollmentEndpoints(this IEndpointRouteBuilder app)
    {
        // ============================================
        // POST - Registrera en student till ett kurstillfälle
        // ============================================
        app.MapPost("/enrollments", async (EnrollStudent useCase, EnrollStudentRequest dto) =>
        {
            var result = await useCase.HandleAsync(dto);

            if (result.Success)
                return Results.Created($"/enrollments/{result.Enrollment!.Id}", result.Enrollment);

            return result.StatusCode switch
            {
                400 => Results.BadRequest(result.Error),
                409 => Results.Conflict(result.Error),
                _ => Results.Problem(result.Error)
            };
        });

        // ============================================
        // GET - Lista registreringar
        // ============================================
        app.MapGet("/enrollments", async (EducationDbContext db) =>
        {
            var enrollments = await db.Enrollments
                .Select(e => new
                {
                    e.Id,
                    e.StudentId,
                    e.CourseInstanceId,
                    e.EnrolledAtUtc,
                    Status = e.Status.ToString()
                })
                .ToListAsync();

            return Results.Ok(enrollments);
        });

        // ============================================
        // GET - Hämta en specifik enrollment
        // ============================================
        app.MapGet("/enrollments/{id:int}", async (EducationDbContext db, int id) =>
        {
            var item = await db.Enrollments
                .Where(e => e.Id == id)
                .Select(e => new
                {
                    e.Id,
                    e.StudentId,
                    e.CourseInstanceId,
                    e.EnrolledAtUtc,
                    Status = e.Status.ToString()
                })
                .FirstOrDefaultAsync();

            return item is null ? Results.NotFound() : Results.Ok(item);
        });

        // ============================================
        // POST - Avregistrera (Cancel) en enrollment
        // ============================================
        app.MapPost("/enrollments/{id:int}/cancel", async (EducationDbContext db, int id) =>
        {
            var enrollment = await db.Enrollments.FindAsync(id);
            if (enrollment is null) return Results.NotFound();

            enrollment.Cancel();
            await db.SaveChangesAsync();

            return Results.NoContent();
        });
    }

    public record EnrollmentCreateDto(int StudentId, int CourseInstanceId);
}