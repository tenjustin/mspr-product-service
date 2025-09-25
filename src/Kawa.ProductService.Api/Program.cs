using Kawa.ProductService.Api.Services;
using Kawa.ProductService.Api.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


using Kawa.ProductService.Api.Database;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.AddServiceDefaults();


builder.AddNpgsqlDbContext<CatalogueDbContext>("product-service-db");
builder.AddRabbitMQClient("messaging");

builder.Services.AddHealthChecks()
    .AddDbContextCheck<CatalogueDbContext>(builder.Configuration.GetConnectionString("product-service-db"))
    .AddRabbitMQ(builder.Configuration.GetConnectionString("messaging")!, name: "rabbitmq");

// Ajouter les contr�leurs � l'application
builder.Services.AddControllers();

// Ajouter les services de messagerie
builder.Services.AddScoped<IMessageBrokerService, MessageBrokerService>();
builder.Services.AddScoped<IMessageHandler<ProductMessage>, ProductMessageHandler>();
builder.Services.AddHostedService<MessageConsumerService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapHealthChecks("/healthz");
app.MapControllers();

app.Run();

public partial class Program { }