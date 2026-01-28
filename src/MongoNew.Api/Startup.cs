
#define CONTAINER_DIAGNOSTICS
using FluentValidation;
using Lamar;
using Microsoft.IdentityModel.Logging;
using MongoNew.Api.Commands.SampleArea;
using MongoNew.Api.Endpoints;
using MongoNew.Api.Validators;
using MongoNew.Core.Identity;
using MongoNew.Core.Validators;
using MongoNew.Data.Abstractions.Services;
using MongoNew.Data.MongoDb;
using MongoNew.Data.MongoDb.Services;
using MongoNew.Infrastructure.Configuration;
using MongoNew.Infrastructure.Extensions;
using MongoNew.ServiceDefaults;

using MongoDB.Driver;



namespace MongoNew.Api;

public class Startup : IStartupRegistry
{
    public void ConfigureServices(IHostApplicationBuilder builder, IServiceCollection services)
    {
        builder.UseStartup <MongoNew.Infrastructure.Startup > ();

        builder.AddBackgroundServices();
        
        builder.AddMongoDBClient("mongonew");
builder.Services.AddScoped<DatabaseContext>(svc =>
{
    var scope = svc.CreateScope();
    return DatabaseContext.Create(scope.ServiceProvider.GetRequiredService<IMongoDatabase>());
});
        
        builder.Configuration
        .AddEnvironmentVariables()
        .AddUserSecrets<Program>(optional: true);
    }

    public void ConfigureApp(WebApplication app, IWebHostEnvironment env)
    {
        app.MapDefaultEndpoints();
        
        app.MapSampleEndpoints();
        
    }

    public void ConfigureScanner(ServiceRegistry services)
    {
        IdentityModelEventSource.ShowPII = true; // show pii info in logs for debugging openid

        services.Scan(scanner =>
        {
            scanner.AssemblyContainingType<SampleValidation>();
            scanner.ConnectImplementationsToTypesClosing(typeof(IValidator<>));
            scanner.TheCallingAssembly();
            scanner.WithDefaultConventions();
        });

        services.For<ISampleService>().Use<SampleService>();
        services.For<IPrincipalProvider>().Use<PrincipalProvider>();
        services.For<IValidatorProvider>().Use<ValidatorProvider>();
        services.For<ICreateSampleCommand>().Use<CreateSampleCommand>();
        services.For<IGetSampleCommand>().Use<GetSampleCommand>();
        services.For<IUpdateSampleCommand>().Use<UpdateSampleCommand>();
    }
    private static void ContainerDiagnostics(IApplicationBuilder app, IHostEnvironment env)
    {
#if CONTAINER_DIAGNOSTICS
        if (!env.IsDevelopment())
            return;

        var container = (IContainer)app.ApplicationServices;
        Console.WriteLine(container.WhatDidIScan());
        Console.WriteLine(container.WhatDoIHave());
#endif
    }
}

public static class StartupExtensions
{
    public static void AddBackgroundServices(this IHostApplicationBuilder builder)
    {
        /* example
        services.Configure<HeartbeatServiceOptions>( x =>
        {
            x.PeriodSeconds = 10;
            x.Text = "ka-thump";
        } );

        services.AddHostedService<HeartbeatService>();       
         */
    }
}

