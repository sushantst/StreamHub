
using Microsoft.AspNetCore.HttpLogging;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// --------------------------------------------------
// OBSERVABILITY CONFIGURATION
// --------------------------------------------------

var serviceName =
    builder.Configuration["OpenTelemetry:ServiceName"] ?? "StreamHub.Api";

var serviceVersion =
    builder.Configuration["OpenTelemetry:ServiceVersion"] ?? "1.0.0";

var environmentName = builder.Environment.EnvironmentName;

// Export telemetry to the OpenTelemetry Collector.
var exportToOtlp =
    builder.Configuration.GetValue<bool>("OpenTelemetry:ExportToOtlp");

// OTLP Collector endpoint.
// Can be overridden through appsettings or environment variables.
var otlpEndpoint =
    builder.Configuration["OpenTelemetry:OtlpEndpoint"]
    ?? "http://localhost:4317";

// --------------------------------------------------
// LOGGING
// --------------------------------------------------

builder.Logging.ClearProviders();

// Structured JSON logs in the console.
builder.Logging.AddJsonConsole();

builder.Logging.AddFilter(
    "Microsoft.AspNetCore.HttpLogging",
    LogLevel.Information);

// OpenTelemetry logging.
builder.Logging.AddOpenTelemetry(options =>
{
    options.IncludeFormattedMessage = true;
    options.IncludeScopes = true;
    options.ParseStateValues = true;

    if (exportToOtlp)
    {
        options.AddOtlpExporter(exporter =>
        {
            exporter.Endpoint = new Uri(otlpEndpoint);
        });
    }
});

// --------------------------------------------------
// SERVICES
// --------------------------------------------------

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// HTTP request logging.
// Deliberately exclude cookies, authorization headers,
// query strings and request/response bodies.
builder.Services.AddHttpLogging(options =>
{
    options.LoggingFields =
        HttpLoggingFields.RequestMethod |
        HttpLoggingFields.RequestPath |
        HttpLoggingFields.ResponseStatusCode |
        HttpLoggingFields.Duration;
});

// --------------------------------------------------
// OPENTELEMETRY: TRACES + METRICS
// --------------------------------------------------

var openTelemetry = builder.Services
    .AddOpenTelemetry()
    .ConfigureResource(resource =>
        resource
            .AddService(
                serviceName: serviceName,
                serviceVersion: serviceVersion)
            .AddAttributes(new Dictionary<string, object>
            {
                ["deployment.environment.name"] = environmentName
            }));

// Distributed tracing.
openTelemetry.WithTracing(tracing =>
{
    tracing
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation();

    if (exportToOtlp)
    {
        tracing.AddOtlpExporter(exporter =>
        {
            exporter.Endpoint = new Uri(otlpEndpoint);
        });
    }
});

// Application and runtime metrics.
openTelemetry.WithMetrics(metrics =>
{
    metrics
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddRuntimeInstrumentation();

    if (exportToOtlp)
    {
        metrics.AddOtlpExporter(exporter =>
        {
            exporter.Endpoint = new Uri(otlpEndpoint);
        });
    }
});

// --------------------------------------------------
// APPLICATION PIPELINE
// --------------------------------------------------

var app = builder.Build();

app.UseHttpLogging();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
