using Microsoft.EntityFrameworkCore;
using PlayboxAPI.Data;
using PlayboxAPI.Repositories;
using PlayboxAPI.Entity;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);
//Services Area
builder.Services.AddScoped<IRepositoryUsuarios, RepositoryUsuarios>();
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddControllers();

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseMySql("name=DefaultConnection", new MySqlServerVersion(new Version(8,0, 36))));
var app = builder.Build();

//Middleware area
app.MapControllers();

app.Run();