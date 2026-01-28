
public class Startup : IStartupRegistry
{
    public IConfiguration Configuration { get; }

    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public void ConfigureContainer(ServiceRegistry services)
    {
        IdentityModelEventSource.ShowPII = true; // show pii info in logs for debugging openid

        // auto-registrations by convention

        services.Scan(_ =>
        {
            _.TheCallingAssembly();
            _.WithDefaultConventions();
        });

        // IOptions<T>
        services.Configure<AzureDetailSettings>(options =>
        {
            options.TenantId = Configuration.GetValue("Azure:TenantId", "");
            options.SubscriptionId = Configuration.GetValue("Azure:SubscriptionId", "");
            options.Location = Configuration.GetValue("Azure:Location", "");
            options.ClientId = Configuration.GetValue("Azure:ClientId", "");
            options.ClientSecret = Configuration.GetValue("Azure:ClientSecret", "");
        });
        services.Configure<AzureKeyVaultSettings>(options =>
        {
            options.VaultName = Configuration.GetValue("Azure:KeyVault:VaultName", "");
            options.ClientId = Configuration.GetValue("Azure:KeyVault:ClientId", "");
            options.ClientSecret = Configuration.GetValue("Azure:KeyVault:ClientSecret", "");
        });

        // configure services
        services.AddCors(c => c.AddPolicy("CorsAllowAll", build =>
        {
            build.AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        }));

        services.AddHttpContextAccessor();

        services.AddControllers()
            .AddJsonOptions(x =>
            {
                x.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                x.JsonSerializerOptions.Converters.Add(new Infrastructure.JsonBoolConverter());
                x.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                x.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
                x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            });

        services.AddOptions<JsonOptions>().Configure(x =>
        {
            x.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
            x.SerializerOptions.Converters.Add(new Infrastructure.JsonBoolConverter());
            x.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            x.SerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
            x.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        });

        
        services.AddHealthChecks()
            .AddMongoDb(
                sp => new MongoClient(Configuration["MongoDb:ConnectionString"]),
                name: "MongoDb Health",
                failureStatus: HealthStatus.Degraded
            );
        

        services.AddApiVersioning(options =>
        {
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.DefaultApiVersion = ApiVersion.Default;
            //Add X-Version in Header
            options.ApiVersionReader = new HeaderApiVersionReader("X-Version");
        });

        services.AddApplicationInsights(Configuration);

        // swagger
        services.AddSwagger(Configuration);

        services.AddDataProtection();

        

        services.AddPipeline((factoryServices, rootProvider) =>
        {
            factoryServices.ProxyService<Api.Identity.IPrincipalProvider>(rootProvider);
            factoryServices.ProxyService<IValidatorProvider>(rootProvider);
        });

        // include implementation registries
        services.IncludeStartupRegistry<Api.Startup>(Configuration);
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env, IHostApplicationLifetime applicationLifetime, ILoggerFactory logFactory)
    {
        ContainerDiagnostics(app, env);

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            TelemetryDebugWriter.IsTracingDisabled = true; // reduce noise in local debug console
        }
        else
        {
            app.UseHsts();
        }

        app.UseSerilogRequestLogging(); // must be called before UseEndpoints

        app.UseRouting();
        app.UseCors(c => // must be called before UseResponseCaching
        {
            c.AllowAnyOrigin();
            c.AllowAnyMethod();
            c.AllowAnyHeader();
        });

        app.UseResponseCaching();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseUncaughtExceptionHandler(c => // important: register middleware before endpoints
        {
            c.IncludeExceptionDetails = Configuration.GetValue("HttpServices:ForwardExceptions", false);
            c.LogException = true;
        });

        app.UseRequestLocalization(new RequestLocalizationOptions()
        {
            DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture("en-US"),
            SupportedCultures = [new CultureInfo("en-US")]
        });

        app.UseEndpoints(c =>
        {
            c.MapControllers();
            c.MapHealthChecks(Infrastructure.HealthChecksFilter.HealthCheckEndpoint);
        });    // Must follow call to UseRouting()

        // Application stopped handling
        app.UseApplicationStopped(applicationLifetime, () => OnApplicationStopped(app.ApplicationServices));

        // Swagger
        app.UseSwagger();

        if (env.IsDevelopment() || env.IsStaging())
        {
            app.UseSwaggerUI(c =>
            {
                c.RoutePrefix = string.Empty; // serve the Swagger UI at the app root (http://localhost:<port>/)
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "MongoNew API V1");

                

                if (!env.IsDevelopment()) return;

                
            });
        }
    }

    private static void ContainerDiagnostics(IApplicationBuilder app, IHostEnvironment env)
    {
#if CONTAINER_DIAGNOSTICS
        if ( !env.IsDevelopment() )
            return;

        var container = (IContainer) app.ApplicationServices;
        Console.WriteLine( container.WhatDidIScan() );
        Console.WriteLine( container.WhatDoIHave() );
#endif
    }
    private static void OnApplicationStopped(IServiceProvider services)
    {
        var client = services.GetRequiredService<ITelemetryClientProvider>().Client;

        // Microsoft recommends adding a delay after the call to Flush()
        // https://docs.microsoft.com/en-us/azure/azure-monitor/app/api-custom-events-metrics#flushing-data

        client.Flush();
        Thread.Sleep(5000);
    }
}