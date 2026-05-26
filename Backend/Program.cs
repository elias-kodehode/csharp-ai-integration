using Backend.Endpoints;
using Backend.Plugins;
using Backend.Repository;
using Backend.Services;
using Microsoft.SemanticKernel;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddCors(cors =>
    cors.AddPolicy("Local", policy =>
        policy
        .AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod()));

builder.Services.AddTransient<IEmployeeRepository,EmployeeRepository>();
builder.Services.AddTransient<DbConnection>();


var model = builder.Configuration["AiModel"] ?? throw new KeyNotFoundException("AiModel");
builder.Services.AddKernel()
    .AddOllamaChatCompletion(model, new Uri("http://ollama:11434"))
    .Plugins.AddFromType<EmployeeDatabasePlugin>();


var app = builder.Build();

using var scope = app.Services.CreateScope();
var repo = scope.ServiceProvider.GetRequiredService<IEmployeeRepository>() as EmployeeRepository;

await repo.EnsureCreatedAsync();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseCors("Local");
app.UseHttpsRedirection();
app.UseFileServer("/index");
app.AddAiEndpoints();
app.Run();