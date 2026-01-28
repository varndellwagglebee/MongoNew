using Aspire.Hosting.ApplicationModel;

namespace MongoNew.AppHost.Extensions;


public static class MongoDatabaseExtensions
{
    public static IResourceBuilder<MongoDBDatabaseResource> AddMongoDBResource(
       this IDistributedApplicationBuilder builder)
    {
        var dbUsername = builder.AddParameter("DbUser", "mongodb", true);
        var dbPassword = builder.AddParameter("DbPassword", "mongodb", secret: true);

        var dbServer = builder.AddMongoDB("mongo", userName: dbUsername, password: dbPassword)
                        .WithMongoExpress()
                        .WithImageTag("latest")
                        .PublishAsConnectionString()
                        .WithDataVolume("mongo-data")
                        .WithContainerName("mongo-container")
                        .WithLifetime(ContainerLifetime.Persistent);

        return dbServer.AddDatabase("mongonew");
    }
}

