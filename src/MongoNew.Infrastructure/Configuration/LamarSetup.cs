
using System.Text.Json;
using System.Text.Json.Serialization;
using FluentValidation;
using Hyperbee.Pipeline.Context;
using Lamar.Microsoft.DependencyInjection;
using MongoNew.Core.Identity;
using MongoNew.Core.Validators;
using MongoNew.Infrastructure.Data;
using MongoNew.Infrastructure.IoC;
using MongoNew.Data.Abstractions.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;



using MongoNew.Data.Abstractions.Services;
using MongoNew.Data.MongoDb.Services;



namespace MongoNew.Infrastructure.Configuration;

public static class LamarSetup
{
    public static void ConfigureLamar(IHostBuilder builder)
    {
        builder.UseLamar(registry =>
        {
            registry.Scan(scan =>
            {
                scan.AssemblyContainingType<RegisterServiceAttribute>();

                scan.WithDefaultConventions();
                scan.ConnectImplementationsToTypesClosing(typeof(IValidator<>));
                scan.Convention<RegisterServiceConvention>();
            });

            // Manual helper registrations
            registry.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            registry.AddSingleton<IPrincipalProvider, PrincipalProvider>();
            registry.AddSingleton<IPipelineContextFactory, PipelineContextFactory>();
            registry.AddSingleton<IValidatorProvider, ValidatorProvider>();
            registry.AddSingleton<ISampleService, SampleService>();
            



            // MVC + JSON settings
            registry.AddControllers()
                    .AddJsonOptions(opts =>
                    {
                        opts.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                        opts.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
                        opts.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                        opts.JsonSerializerOptions.Converters.Add(new JsonBoolConverter());
                        opts.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                    });
        });
    }
}
