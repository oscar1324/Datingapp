using API.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>( option =>
{
    option.UseSqlite(builder.Configuration.GetConnectionString("defaultConnection"));
});

var app = builder.Build();

app.MapControllers();

app.Run();
