using Microsoft.EntityFrameworkCore;
using MyBackendApp;
using MyBackendApp.Models;
using MyBackendApp.Services;
using QuestPDF;

var builder = WebApplication.CreateBuilder(args);
// register services
//builder.Services.AddControllers();
builder.Services.AddScoped<Ivoterservice, VoterService>();
// In Program.cs
builder.Services.AddScoped<IPdfService, PdfService>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("VoterConnection")));
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Professional;


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
