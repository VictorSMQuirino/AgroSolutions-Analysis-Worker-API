using AgroSolutions_AnalysisWorker.API.Config;
using AgroSolutions_AnalysisWorker.API.Endpoints;
using AgroSolutions_AnalysisWorker.API.Middlewares;
using AgroSolutions_AnalysisWorker.Application;
using AgroSolutions_AnalysisWorker.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddExceptionHandler<ExceptionHandlingMiddleware>();
builder.Services.AddProblemDetails();

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.ConfigureCors();
builder.Services.ConfigureOpenTelemetry(builder.Environment.ApplicationName);
builder.Services.ConfigureMassTransit(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();

await SeedConfig.EnsureMigrationsAplied(app.Services);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<LoggingMiddleware>();

app.UseCors("CorsPolicy");

app.MapSensorReadingEndpoints();

app.UseHttpsRedirection();

app.MapAnalysisEndpoints();

app.MapPrometheusScrapingEndpoint();

await app.RunAsync();
