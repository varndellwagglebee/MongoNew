using System.Text.Json;
using System.Text.Json.Serialization;
using Asp.Versioning;
using Hyperbee.Pipeline;
using Lamar;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Logging;
using Microsoft.OpenApi;
using System;
using MongoNew.Core.Validators;
using MongoNew.Infrastructure.Configuration;
using MongoNew.Infrastructure.Extensions;
using MongoNew.Infrastructure.Data;
using MongoNew.Infrastructure.IoC;

using MongoNew.Data.MongoDb;




using AzureKeyVaultEmulator.Aspire.Client;


namespace MongoNew.Infrastructure;

public class Startup : IStartupRegistry
{
    public void ConfigureServices(IHostApplicationBuilder builder, IServiceCollection services)
    {
        services.AddCors(c => c.AddPolicy("CorsAllowAll", build =>
        {
            build.AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        }));

        services.AddHttpContextAccessor();
        services.AddHttpClient();

        services.AddApiVersioning(options =>
        {
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.DefaultApiVersion = ApiVersion.Default;
            options.ApiVersionReader = new HeaderApiVersionReader("X-Version");
        });

        services.AddControllers()
        .AddJsonOptions(x =>
        {
            // serialize enums as strings in api responses (e.g. Color)
            x.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            x.JsonSerializerOptions.Converters.Add(new JsonBoolConverter());
            x.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            x.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
            x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        });

        services.AddDataProtection();

        

        
        //Azure Key Vault integration
        var vaultUri = builder.Configuration.GetConnectionString("keyvault");
        if (vaultUri != null && vaultUri.Contains("localhost", StringComparison.OrdinalIgnoreCase))
        {
            //Integration using emulator with Secrets, keys, only implementation
            builder.Services.AddAzureKeyVaultEmulator(vaultUri, secrets: true, keys: true, certificates: false);
        }
        else
        {
            builder.Configuration.AddAzureKeyVaultSecrets(connectionName: "keyvault");
        }
        

        

        // Add Pipeline and Proxy Service
        services.AddPipeline((factoryServices, rootProvider) =>
        {
            factoryServices.ProxyService<IValidatorProvider>(rootProvider);
        });

        // Add Swagger for API documentation
        services.AddEndpointsApiExplorer(); //This has to go first
        
        services.AddSwaggerGen();
        

        // Add services to the container before calling Build
        builder.Services.AddProblemDetails();

        
    }

    public void ConfigureApp(WebApplication app, IWebHostEnvironment env)
    {
        // Configure the HTTP request pipeline.
        app.UseExceptionHandler();
        app.UseSwagger(options =>
        {
            options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_1;
        });

        

        // Use appropriate middleware based on the environment
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.UseSwaggerUI(c =>
           {
               c.SwaggerEndpoint("/swagger/v1/swagger.json", "MongoNew API v1");
               c.RoutePrefix = string.Empty;
               
           });
        }
        else
        {
            app.UseHsts();
            // General middleware setup
            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseCors(c => // must be called before UseResponseCaching
            {
                c.AllowAnyOrigin();
                c.AllowAnyMethod();
                c.AllowAnyHeader();
            });
        }
    }

    public void ConfigureScanner(ServiceRegistry services)
    {
        IdentityModelEventSource.ShowPII = true; // show pii info in logs for debugging openid

        services.Scan(scanner =>
        {
            scanner.TheCallingAssembly();
            scanner.WithDefaultConventions();
            scanner.WithRegisterServiceConventions();
        });
    }
}