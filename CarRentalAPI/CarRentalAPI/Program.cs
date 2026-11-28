using CarRentalAPI.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// 1. Allow any origin to call the API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});

builder.Services.AddControllers();

// 2. Database access (connection string "DefaultConnection" in appsettings.json)
builder.Services.AddSingleton<Db>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseCors("AllowAll");

// 3. Serve the web pages in wwwroot (index.html opens by default)
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();
