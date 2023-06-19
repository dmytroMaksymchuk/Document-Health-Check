using Microsoft.OpenApi.Models;
using System.Reflection;
using sun.print.resources;
using webapi.Attributes;
using webapi.DocumentModule;
using webapi.Exceptions.ExceptionFilters;
using webapi.FeatureExtractor;
using webapi.Python;
using webapi.Services;

namespace webapi;

/// <summary>
/// Class meant to do all the configuration for starting up the application
/// </summary>
public class Startup
{

    /// <summary>
    /// Configuration properties of the application
    /// </summary>
    public IConfiguration ConfigRoot { get; }

    /// <summary>
    /// Constructor used for usecases that do not need the full app
    /// </summary>
    public Startup() {}

    /// <summary>
    /// Constructor for building the main webApplication
    /// </summary>
    /// <param name="configuration"></param>
    public Startup(IConfiguration configuration)
    {
        ConfigRoot = configuration;
    }

    /// <summary>
    /// Adds all the used services to the application
    /// </summary>
    /// <param name="services">The serviceCollection to add to</param>
    public void ConfigureServices(IServiceCollection services)
    {
        AddModules(services);
        services.AddSingleton<DocumentService>();
        services.AddSingleton<ModuleService>();
        services.AddSingleton<FeatureExtractorService>();
        services.AddSingleton<NLPService>();
        services.AddSingleton<CSVreader>();
        services.AddSingleton<ModelLoader>();
        services.AddSingleton<PythonProcessFactory>();
        services.AddSingleton<ConfigurationBuilder>();

        services.AddControllers(options =>
        {
            options.Filters.Add<UncaughtExceptionFilter>(); // Register the filter
        });
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Document health check",
                Version = "v1"
            });
            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            c.IncludeXmlComments(xmlPath);
        });
    }

    /// <summary>
    /// Does final configuration for tha app to run and runs it
    /// </summary>
    /// <param name="app">The app to run</param>
    /// <param name="env">The environment of the app</param>
    public void Configure(WebApplication app, IWebHostEnvironment env)
    {
        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();
        app.Run();
    }

    /// <summary>
    /// Gathers all the modules, creates singleton instances for them and adds them
    /// to the services of the application so they can found via dependency injection
    /// </summary>
    /// <param name="services">The serviceCollection to add the modules to</param>
    public void AddModules(IServiceCollection services)
    {
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            foreach (Type type in assembly.GetTypes())
            {
                if (type.GetCustomAttribute<DocumentModuleAttribute>() != null)
                {
                    services.AddSingleton(typeof(IModule), type);
                }
            }
        }
    }
}