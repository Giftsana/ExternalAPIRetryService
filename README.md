##Features

- Calls external REST API using HttpClient
- Maps external DTOs to internal models
- Structured logging using ILogger
- Retry policy using .NET Resilience pipeline
- Retries transient pipeline upto 3 times
- Does not retry 400/404 client errors

-Unit tests cover service mapping and external API failure handling using
mocked HttpMessageHandler.