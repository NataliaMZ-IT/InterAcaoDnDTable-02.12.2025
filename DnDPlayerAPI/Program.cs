using DnDPlayerAPI.Data;
using DnDPlayerAPI.Repositories;
using DnDPlayerAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddScoped<ConnectionDB>();

builder.Services.AddScoped<CharacterRepository>();
builder.Services.AddScoped<CharacterService>();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
