using System.Reflection;
using Microsoft.OpenApi.Models;
using webapi.Attributes;
using webapi.DocumentModule;
using webapi.Exceptions.ExceptionFilters;
using webapi.FeatureExtractor;
using webapi.Python;
using webapi.Services;

namespace webapi;

class Program
{

    /// <summary>
    /// Main method of the application
    ///
    /// Train:
    /// Trains all the specified modules if they can be trained
    ///
    /// Default:
    /// Instantiates the main application and runs it
    /// </summary>
    /// <param name="args">Arguments of the program, can specify to run the default program or the train program</param>
    static void Main(string[] args)
    {
        if (args.Length > 0 && args[0].Equals("train"))
        {
            // this field is accessible from anywhere in the application in case information about the context is needed.
            AppContext.SetData("train", true);

            IServiceCollection services = new ServiceCollection();
            AddModules(services);
            IServiceProvider provider = services.BuildServiceProvider();

            var moduleService = new ModuleService(provider.GetServices<IModule>());

            var toBeTrained = args.Skip(1).ToList();
            moduleService.Train(toBeTrained);
        }
        else 
        {
            AppContext.SetData("train", false);
            var builder = WebApplication.CreateBuilder(args);

            // Add beans
            AddModules(builder.Services);
            builder.Services.AddSingleton<DocumentService>();
            builder.Services.AddSingleton<ModuleService>();
            builder.Services.AddSingleton<FeatureExtractorService>();
            builder.Services.AddSingleton<NLPService>();
            builder.Services.AddSingleton<CSVreader>();
            builder.Services.AddSingleton<ModelLoader>();
            builder.Services.AddSingleton<PythonProcessFactory>();
            
            builder.Services.AddControllers(options =>
            {
                options.Filters.Add<UncaughtExceptionFilter>(); // Register the filter
            });
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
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

            var app = builder.Build();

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
    }

    /// <summary>
    /// Gathers all the modules, creates singleton instances for them and adds them
    /// to the services of the application so they can found via dependency injection
    /// </summary>
    /// <param name="services">The serviceCollection to add the modules to</param>
    private static void AddModules(IServiceCollection services)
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