using CourseHub.Infrastructure.Data;
using CourseHub.Infrastructure.Repositories;
using CourseHub.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// 1?? ????? ???????
builder.Services.AddControllers();

// DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register repository
builder.Services.AddScoped<ICourseRepository, EfCourseRepository>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "CourseHub API", Version = "v1" });
});

var app = builder.Build();

// 2?? Middleware pipeline

app.UseHttpsRedirection();

// Swagger ??? ?? ?????? ?????????
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "CourseHub API v1");
    });
}

app.UseAuthorization();

// Map Controllers
app.MapControllers();

app.Run();
