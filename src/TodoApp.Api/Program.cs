using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using TodoApp.Api.Middleware;
using TodoApp.Infrastructure;
using TodoApp.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        // Enums como string no JSON: "Pending" em vez de 0
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "To-Do API",
        Version = "v1",
        Description = "API REST para gestão de tarefas — CRUD, filtros, busca, ordenação e paginação."
    });
});

// CORS liberado para desenvolvimento (caso queira rodar o front separado)
builder.Services.AddCors(options =>
{
    options.AddPolicy("Dev", policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

// Cria o banco SQLite automaticamente na primeira execução
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "To-Do API v1");
});

app.UseCors("Dev");

// Serve o front (wwwroot/index.html) na raiz
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();
