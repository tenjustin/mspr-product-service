using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var pgDb = builder.AddPostgres("postgres")
    .WithDataVolume()
    .WithPgAdmin()
    .AddDatabase("product-service-db");

var api = builder.AddProject<Kawa_ProductService_Api>("api")
    .WithReference(pgDb)
    .WaitFor(pgDb);
    
builder.Build().Run();