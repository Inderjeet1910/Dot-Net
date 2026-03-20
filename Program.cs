using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using UserManagementAPI.Middleware;
using UserManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "User Management API", Version = "v1" });
});

// Register UserService as Singleton (in-memory store)
builder.Services.AddSingleton<IUserService, UserService>();

// Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var app = builder.Build();

// Middleware pipeline (order matters!)
app.UseMiddleware<ErrorHandlingMiddleware>();   // 1. Error handling first
app.UseMiddleware<AuthenticationMiddleware>(); // 2. Auth second
app.UseMiddleware<LoggingMiddleware>();        // 3. Logging last

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();