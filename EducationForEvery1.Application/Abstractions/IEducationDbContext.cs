using EducationForEvery1.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EducationForEvery1.Application.Abstractions;

/// En "port" (abstraction) som Application-lagret kan använda för att komma åt data.
/// Poängen: Application ska inte behöva referera Infrastructure (t.ex. EducationDbContext).
public interface IEducationDbContext
{
    // DbSet<T> är EF Core's "tabeller" som vi kan query:a mot.
    DbSet<Student> Students { get; }
    DbSet<Course> Courses { get; }
    DbSet<CourseInstance> CourseInstances { get; }
    DbSet<Enrollment> Enrollments { get; }

    // Sparar ändringar (INSERT/UPDATE/DELETE) till databasen.
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}