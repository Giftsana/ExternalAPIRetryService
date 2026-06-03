using System.Net;
using ExternalAPIRetryService.Service;
using Polly;
using Polly.Retry;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddLogging(logging =>
{
    logging.AddConsole();
    logging.AddDebug();
});
//Register HttpClient
builder.Services.AddHttpClient<ICustomerService, CustomerService>()
    .AddResilienceHandler("customer-retry-pipeline", (pipelineBuilder, context) => // 1. Use AddResilienceHandler
    {
        // 2. Resolve the logger safely from the context's ServiceProvider
        var logger = context.ServiceProvider.GetRequiredService<ILogger<CustomerService>>();

        // 3. Define and add the precise retry strategy
        pipelineBuilder.AddRetry(new RetryStrategyOptions<HttpResponseMessage>
        {
            MaxRetryAttempts = 3,
            Delay = TimeSpan.FromSeconds(2),
            BackoffType = DelayBackoffType.Constant,

            // Only retry on 5xx Errors or Timeouts (Bypasses 400 and 404)
            ShouldHandle = new PredicateBuilder<HttpResponseMessage>()
                .Handle<TaskCanceledException>()
                .Handle<HttpRequestException>()
                .HandleResult(response => response.StatusCode >= HttpStatusCode.InternalServerError),

            // 4. Safely execute logging on every retry attempt
            OnRetry = args =>
            {
                logger.LogWarning(
                    "Attempt {AttemptNumber} failed. Reason: {Reason}. Retrying...",
                    args.AttemptNumber + 1,
                    args.Outcome.Exception?.Message ?? $"HTTP {(int)args.Outcome.Result!.StatusCode}"
                );
                return default;
            }
        });
    });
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
