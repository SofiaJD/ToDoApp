
using Microsoft.EntityFrameworkCore;
using ToDoApp.API.Data;

var builder = WebApplication.CreateBuilder(args);

// Registrar servicios
builder.Services.AddControllers();

builder.Services.AddDbContext<ToDoAppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// Configuración HTTP
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();

app.MapControllers();

app.Run();