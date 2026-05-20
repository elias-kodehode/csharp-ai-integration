using Backend.Models;
using Backend.Plugins;
using Backend.Repository;
using Backend.Services;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.Ollama;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddCors(cors =>
    cors.AddPolicy("Local", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddTransient<EmployeeRepository>();
builder.Services.AddTransient<DbConnection>();

builder.Services.AddKernel()
    .AddOllamaChatCompletion("qwen2.5:3b", new Uri("http://ollama:11434"))
    .Plugins.AddFromType<DBPlugin>();


var app = builder.Build();

using var scope = app.Services.CreateScope();
await scope.ServiceProvider.GetRequiredService<EmployeeRepository>().EnsureCreatedAsync();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseCors("Local");
app.UseHttpsRedirection();


app.UseFileServer("/index");


//validate prompt
app.Use(async (ctx, next) =>
{
    var logger = ctx.RequestServices.GetService<ILogger<Program>>()!;
    var config = ctx.RequestServices.GetService<IConfiguration>();

    var bannedPhrases = config!
        .GetSection("BannedPhrases")
        .Get<List<string>>();

    if (ctx.Request.Path.Value?.Contains("prompt") == true)
    {
        ctx.Request.EnableBuffering();
        using var reader = new StreamReader(
            ctx.Request.Body,
            Encoding.UTF8,
            leaveOpen: true);

        var body = await reader.ReadToEndAsync();

        logger.LogInformation("Incoming prompt: {Body}", body);
        ctx.Request.Body.Position = 0;
        if (string.IsNullOrWhiteSpace(body))
        {
            ctx.Response.StatusCode = 400;
            await ctx.Response.WriteAsync("Request body is empty");
            return;
        }

        if (bannedPhrases!.Any(phrase =>
            body.Contains(phrase, StringComparison.OrdinalIgnoreCase)))
        {
            ctx.Response.StatusCode = 400;
            await ctx.Response.WriteAsync("BANNED PHRASE");
            return;
        }
    }

    await next();
});

var group = app.MapGroup("/api/");
{
    group.MapGet("/employees", async (EmployeeRepository employeeRepository) =>
    {
        var employees = await employeeRepository.GetAllEmployeesAsync();
        return Results.Ok(employees);
    });

    group.MapGet("/employees/{id}", async (int id, EmployeeRepository employeeRepository) =>
    {
        var employee = await employeeRepository.GetEmployeeByIdAsync(id);
        return employee is not null ? Results.Ok(employee) : Results.NotFound();
    });

    group.MapPost("/employees", async (CreateEmployeeRequest request, EmployeeRepository employeeRepository) =>
    {


        var success = await employeeRepository.CreateEmployee(new Employee
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
        });

        return success ? Results.Ok() : Results.BadRequest();
    });
}



app.MapPost("/prompt", async (Kernel kernel, Prompt prompt, ILogger<Kernel> logger) =>
{
    var settings = new OllamaPromptExecutionSettings
    {
        FunctionChoiceBehavior = FunctionChoiceBehavior.Auto(),
        Temperature = 0
    };
    var result = await kernel.InvokePromptAsync(prompt.Value, new(settings));
    logger.LogInformation("PROMPT FINISHED EXECUTING");
    return Results.Ok(result.ToString());
});



app.MapPost("/prompt-stream", async (
    Kernel kernel,
    Prompt prompt,
    ILogger<Kernel> logger) =>
{
    var settings = new OllamaPromptExecutionSettings
    {
        FunctionChoiceBehavior = FunctionChoiceBehavior.Auto(),
        Temperature = 0
    };

    return Results.Stream(async stream =>
    {
        await foreach (var chunk in kernel.InvokePromptStreamingAsync(prompt.Value, new(settings)))
        {
            var text = chunk.ToString();
            logger.LogInformation("TOKEN: {Token}", text);
            var bytes = Encoding.UTF8.GetBytes(text);

            await stream.WriteAsync(bytes);
            await stream.FlushAsync();
        }
        logger.LogInformation("PROMPT FINISHED EXECUTING");

    }, "text/plain");
});




app.MapGet("/test", async (Kernel kernel) =>
{
    var result = await kernel.InvokePromptAsync("Say hello");
    return Results.Ok(result.ToString());
});



app.Run();



record Prompt(string Value);

record CreateEmployeeRequest(
    string FirstName,
    string LastName,
    string Email
);