
using MongoNew.AppHost.Extensions;
using Aspire.Hosting.ApplicationModel;

var builder = DistributedApplication.CreateBuilder(args);



//Key Vault Resource
var keyVault = builder.AddKeyVaultResource();



// Application Insights Resource
var insights = builder.AddAppInsightsResource();


var projectdb = builder.AddMongoDBResource();


var apiServiceBuilder = builder.AddProject<Projects.MongoNew_Api>("mongonew-api")
    .WaitFor(projectdb)
    .WithReference(projectdb)
    .WithExternalHttpEndpoints()
    
    .WaitFor(keyVault)
    .WithReference(keyVault)
    


    .WithHttpHealthCheck("/alive")
    .WithHttpHealthCheck("/health");

var migrationsBuilder = builder.AddProject<Projects.MongoNew_Migrations>("mongonew-migrations")
    .WaitFor(projectdb)
    .WithReference(projectdb);

apiServiceBuilder = apiServiceBuilder.WaitFor(insights);
apiServiceBuilder = apiServiceBuilder.WithReference(insights);
migrationsBuilder = migrationsBuilder.WithReference(insights);

builder.Build().Run();