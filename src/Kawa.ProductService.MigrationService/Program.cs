using Kawa.ProductService.Api.Database;
using Kawa.ProductService.MigrationService;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddHostedService<Worker>();

builder.Services.AddOpenTelemetry()
    .WithTracing(tracing => tracing.AddSource(Worker.ActivitySourceName));

builder.AddNpgsqlDbContext<CatalogueDbContext>("product-service-db");

var host = builder.Build();
host.Run();
