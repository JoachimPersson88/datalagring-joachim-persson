using EducationForEvery1.Endpoints;
using EducationForEvery1.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using EducationForEvery1.Application.Enrollments;
using EducationForEvery1.Application.Abstractions;

var builder = WebApplication.CreateBuilder(args);

if (!builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddDbContext<EducationDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("EducationDb")));

    builder.Services.AddScoped<IEducationDbContext>(sp =>
    sp.GetRequiredService<EducationDbContext>());
}

builder.Services.AddScoped<EnrollStudent>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapCourseEndpoints();
app.MapStudentEndpoints();
app.MapCourseInstanceEndpoints();
app.MapEnrollmentEndpoints();

app.Run();

public partial class Program { }