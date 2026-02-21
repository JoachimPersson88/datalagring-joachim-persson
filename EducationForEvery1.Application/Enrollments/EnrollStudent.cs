using EducationForEvery1.Application.Abstractions;
using EducationForEvery1.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EducationForEvery1.Application.Enrollments;

/// <summary>
/// Use case / service som innehåller affärslogiken för att registrera en student
/// till ett kurstillfälle (Enrollment).
///
/// Denna klass ska kallas från endpointen (Presentation),
/// men endpointen ska INTE innehålla affärslogiken.
/// </summary>
public sealed class EnrollStudent
{
    // Vi ber bara om en abstraction (IEducationDbContext) istället för InfrastructureDbContext direkt.
    private readonly IEducationDbContext _db;

    public EnrollStudent(IEducationDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Kör use caset "registrera student".
    /// Returnerar en "response" som endpointen kan översätta till HTTP-resultat.
    /// </summary>
    public async Task<EnrollStudentResponse> HandleAsync(
        EnrollStudentRequest request,
        CancellationToken ct = default)
    {
        // --------------------------------------------
        // 1) Kontroll: Student finns?
        // --------------------------------------------
        var studentExists = await _db.Students.AnyAsync(s => s.Id == request.StudentId, ct);
        if (!studentExists)
        {
            // 400 Bad Request eftersom klienten skickade ett StudentId som inte finns
            return EnrollStudentResponse.BadRequest($"StudentId {request.StudentId} finns inte.");
        }

        // --------------------------------------------
        // 2) Kontroll: CourseInstance finns + hämta Capacity
        //    (vi projicerar bara ut det vi behöver)
        // --------------------------------------------
        var instance = await _db.CourseInstances
            .Where(ci => ci.Id == request.CourseInstanceId)
            .Select(ci => new { ci.Id, ci.Capacity })
            .FirstOrDefaultAsync(ct);

        if (instance is null)
        {
            return EnrollStudentResponse.BadRequest($"CourseInstanceId {request.CourseInstanceId} finns inte.");
        }

        // --------------------------------------------
        // 3) Kontroll: redan registrerad som Active?
        // --------------------------------------------
        var alreadyEnrolled = await _db.Enrollments.AnyAsync(e =>
            e.StudentId == request.StudentId &&
            e.CourseInstanceId == request.CourseInstanceId &&
            e.Status == EnrollmentStatus.Active, ct);

        if (alreadyEnrolled)
        {
            // 409 Conflict eftersom resursen redan "finns" (dublett)
            return EnrollStudentResponse.Conflict("Studenten är redan registrerad på detta kurstillfälle.");
        }

        // --------------------------------------------
        // 4) Kontroll: finns det plats kvar?
        //    (räknar bara aktiva enrollments)
        // --------------------------------------------
        var activeCount = await _db.Enrollments.CountAsync(e =>
            e.CourseInstanceId == request.CourseInstanceId &&
            e.Status == EnrollmentStatus.Active, ct);

        if (activeCount >= instance.Capacity)
        {
            return EnrollStudentResponse.Conflict("Kurstillfället är fullt.");
        }

        // --------------------------------------------
        // 5) Skapa enrollment (domänobjekt)
        // --------------------------------------------
        var enrollment = new Enrollment(request.StudentId, request.CourseInstanceId);

        // Lägger till i "tabellen" Enrollments (EF trackar entityn)
        _db.Enrollments.Add(enrollment);

        // Sparar i databasen (INSERT)
        await _db.SaveChangesAsync(ct);

        // --------------------------------------------
        // 6) Returnera "Created" med data som endpoint kan svara med
        // --------------------------------------------
        return EnrollStudentResponse.Created(new EnrollmentDto(
            enrollment.Id,
            enrollment.StudentId,
            enrollment.CourseInstanceId,
            enrollment.EnrolledAtUtc,
            enrollment.Status
        ));
    }
}

/// <summary>
/// Input till use caset (motsvarar DTO från API:t).
/// </summary>
public record EnrollStudentRequest(int StudentId, int CourseInstanceId);

/// <summary>
/// DTO som vi returnerar vid lyckad registrering.
/// (Endpointen kan returnera denna som JSON.)
/// </summary>
public record EnrollmentDto(
    int Id,
    int StudentId,
    int CourseInstanceId,
    DateTime EnrolledAtUtc,
    EnrollmentStatus Status);

/// <summary>
/// Ett enkelt "result-objekt" så att Application kan signalera:
/// - lyckad/ej lyckad
/// - vilken HTTP-status som passar
/// - felmeddelande eller payload
/// </summary>
public sealed record EnrollStudentResponse(
    bool Success,
    int StatusCode,
    string? Error,
    EnrollmentDto? Enrollment)
{
    public static EnrollStudentResponse Created(EnrollmentDto dto)
        => new(true, 201, null, dto);

    public static EnrollStudentResponse BadRequest(string message)
        => new(false, 400, message, null);

    public static EnrollStudentResponse Conflict(string message)
        => new(false, 409, message, null);
}