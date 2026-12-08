using Microsoft.EntityFrameworkCore;
using TripPlannerApi.Data;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();


builder.Services.AddDbContext<TripContext>(options =>                              // ← חדש
    options.UseSqlServer(builder.Configuration.GetConnectionString("TripDb")));     // ← חדש

// Swagger: סורק את ה-Controllers ובונה מהם תיעוד
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();   // מגיש את קובץ התיעוד בכתובת /swagger/v1/swagger.json
    app.UseSwaggerUI(); // מגיש את הממשק הגרפי בכתובת /swagger
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
