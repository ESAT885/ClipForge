using ClipForge.Api.Context;
using ClipForge.Api.Services.Data;
using ClipForge.Api.Services.File;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseInMemoryDatabase("ClipForgeDb");
});
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVue", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173", "http://localhost:5174") // Vue dev server
            .AllowAnyHeader()
            .AllowAnyMethod()
            .WithExposedHeaders("Content-Disposition");
    });
});
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IVideoService, VideoService>();
builder.Services.AddScoped<IVideoFileService, VideoFileService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

}
app.UseCors("AllowVue");
app.UseHttpsRedirection();
app.MapScalarApiReference();
app.UseAuthorization();

app.MapControllers();

app.Run();
