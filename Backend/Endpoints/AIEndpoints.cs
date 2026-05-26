using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.Ollama;
using System.Text;

namespace Backend.Endpoints;

public static class AIEndpoints
{
    public static void AddAiEndpoints(this WebApplication app)
    {


        const string PromptText = """
            You are an HR assistant.

            When users ask to create employees:
            - ALWAYS call create_employee
            - ALWAYS fill all arguments, firstName, lastName, email
            - NEVER leave arguments empty
            """;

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



        app.MapPost("/prompt", async (
            Kernel kernel,
            Prompt prompt,
            ILogger<Kernel> logger, 
            IChatCompletionService chatCompletion,
            CancellationToken cancellationToken = default) =>
        {
            var settings = new OllamaPromptExecutionSettings
            {
                FunctionChoiceBehavior = FunctionChoiceBehavior.Required(),
                Temperature = 0.5f
            };

            var history = new ChatHistory();
            history.AddSystemMessage(PromptText);

            history.AddUserMessage(prompt.Value);

            var result = await chatCompletion.GetChatMessageContentAsync(history, settings, kernel, cancellationToken);
            logger.LogInformation("PROMPT FINISHED EXECUTING");
            return Results.Ok(result.ToString());
        });


        app.MapPost("/prompt-stream", async (
            Kernel kernel,
            Prompt prompt,
            ILogger<Kernel> logger,
            IChatCompletionService chatCompletion,
            CancellationToken cancellationToken = default) =>
        {
            var settings = new OllamaPromptExecutionSettings
            {
                FunctionChoiceBehavior = FunctionChoiceBehavior.Required(),
                Temperature = .5f
            };

            var history = new ChatHistory();
            history.AddSystemMessage(PromptText);

            history.AddUserMessage(prompt.Value);

            return Results.Stream(async stream => { 
                await foreach(var chunk in chatCompletion.GetStreamingChatMessageContentsAsync(history, settings, kernel, cancellationToken))
                {
                    var text = chunk.ToString();
                    logger.LogInformation("TOKEN: {Token}", text);
                    var bytes = Encoding.UTF8.GetBytes(text);

                    await stream.WriteAsync(bytes);
                    await stream.FlushAsync();
                }
                logger.LogInformation("Prompt finished executing");
            }, "text/plain");
        });




        app.MapGet("/test", async (Kernel kernel) =>
        {
            var result = await kernel.InvokePromptAsync("Say hello");
            return Results.Ok(result.ToString());
        });


    }
}
record Prompt(string Value);

record CreateEmployeeRequest(
    string FirstName,
    string LastName,
    string Email
);