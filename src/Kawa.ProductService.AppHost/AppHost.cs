using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var pgDb = builder.AddPostgres("postgres")
    .WithDataVolume()
    .WithPgAdmin()
    .AddDatabase("product-service-db");

var username = builder.AddParameter("username", "username");
var password = builder.AddParameter("password", "password");

var rabbitmq = builder.AddRabbitMQ("messaging", username, password)
                      .WithManagementPlugin();

var migration = builder.AddProject<Kawa_ProductService_MigrationService>("migration")
    .WithReference(pgDb)
    .WaitFor(pgDb);


var api = builder.AddProject<Kawa_ProductService_Api>("api")
    .WithReference(migration)
    .WithReference(rabbitmq)
    .WithReference(pgDb)
    .WaitFor(migration)
    .WaitFor(rabbitmq);

builder.Build().Run();