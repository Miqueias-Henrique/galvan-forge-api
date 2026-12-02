using System.Text.Json.Serialization;
using GalvanForge.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("GalvanForge")
    ?? throw new InvalidOperationException("Connection string 'GalvanForge' não configurada.");
builder.Services.AddDbContext<GalvanForgeDbContext>(o => o.UseSqlServer(connectionString));

var app = builder.Build();

// Swagger fica ligado em todos os ambientes para o projeto ser navegável online.
app.UseSwagger();
app.UseSwaggerUI();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

app.Run();

// Exposto para testes de integração futuros (WebApplicationFactory).
public partial class Program { }
