using EducationForEvery1.Endpoints;
using EducationForEvery1.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using EducationForEvery1.Application.Enrollments;
using EducationForEvery1.Application.Abstractions;
using EducationForEvery1.Application.CourseInstances;

var builder = WebApplication.CreateBuilder(args);

// ======================================================
// DATABASE
// ======================================================
// I vanlig körning (Development/Production) vill vi använda SQL Server.
// I tester (Testing) vill vi INTE registrera SQL Server här, eftersom
// TestApplication/WebApplicationFactory ersätter DbContext med InMemory.
if (!builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddDbContext<EducationDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("EducationDb")));
}

// Den gör att Application-lagret kan be om IEducationDbContext utan att
// känna till Infrastructure-klassen EducationDbContext.
// I tester finns EducationDbContext ändå (registreras i TestApplication).
builder.Services.AddScoped<IEducationDbContext>(sp =>
    sp.GetRequiredService<EducationDbContext>());

// ======================================================
// APPLICATION USE CASES / SERVICES
// ======================================================
builder.Services.AddScoped<EnrollStudent>();
builder.Services.AddScoped<CreateCourseInstance>();
builder.Services.AddScoped<GetCourseInstances>();
builder.Services.AddScoped<GetCourseInstanceById>();
builder.Services.AddScoped<DeleteCourseInstance>();

// ======================================================
// API / SWAGGER
// ======================================================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", p =>
        p.WithOrigins("http://localhost:5173")
         .AllowAnyHeader()
         .AllowAnyMethod());
});
var app = builder.Build();
app.UseCors("Frontend");

app.UseSwagger();
app.UseSwaggerUI();

// ======================================================
// ENDPOINTS
// ======================================================
app.MapCourseEndpoints();
app.MapStudentEndpoints();
app.MapCourseInstanceEndpoints();
app.MapEnrollmentEndpoints();

app.Run();

// Viktigt för WebApplicationFactory<Program> i integrationstester
public partial class Program { }