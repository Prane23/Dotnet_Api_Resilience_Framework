
using Error_Handling.Extensions;
using Error_Handling.Middleware;
using Serilog;
var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog();
// 1. Logging (Serilog)
Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .Enrich.WithCorrelationId()
    .Enrich.WithMachineName()
    .Enrich.WithEnvironmentUserName()
    .WriteTo.Console(
        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} TraceId={TraceId}{NewLine}{Exception}"
    )
    // 1?? JSON Structured Log File
    .WriteTo.File(
        path: "logs/log.json",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7,
        shared: true,
        formatter: new Serilog.Formatting.Json.JsonFormatter()
    )
    // 2?? Errors Only Log File
    .WriteTo.File(
        path: "logs/error.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 14,
        restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Error,
        shared: true,
        outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff}] [{Level}] {Message:lj} TraceId={TraceId}{NewLine}{Exception}"
    )
    .WriteTo.Seq("http://localhost:5341")
    .CreateLogger();




// Add services to the container.
// 2. Controllers + Validation
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi


// 3. Health Checks
builder.Services.AddHealthChecks();


// 4. Polly Resilience
builder.Services.AddResiliencePolicies();

// 5. OpenAPI for documentation
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();


app.UseHttpsRedirection();


// 6. Correlation ID Middleware
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseSerilogRequestLogging();
app.UseMiddleware<RequestResponseLoggingMiddleware>(); // full body logs

// 7. Global Error Handling Middleware
app.UseMiddleware<ErrorHandlingMiddleware>();


// 8. Routing
app.UseRouting();

app.UseAuthorization();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

// 9. Health Endpoint
app.MapHealthChecks("/health");


app.Run();
