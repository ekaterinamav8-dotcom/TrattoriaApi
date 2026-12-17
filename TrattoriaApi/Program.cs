using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TrattoriaApi.Data;
using TrattoriaApi.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<
    IPasswordHasher<Employee>,
    PasswordHasher<Employee>>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<TrattoriaBDContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TrattoriaBD")));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();
app.Run();