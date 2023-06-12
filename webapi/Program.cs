using System.Reflection;
using webapi.Attributes;
using webapi.DocumentModule;
using webapi.Exceptions.ExceptionFilters;
using webapi.Python;
using webapi.Services;

namespace webapi;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length > 0 && args[0].Equals("train"))
        {
            //var moduleService = new ModuleService();

            //var toBeTrained = args.Skip(1).ToList();
            //moduleService.Train(toBeTrained);
            
            //this field is accessible from anywhere in the application in case information about the context is needed.
            AppContext.SetData("train", true);
        }
        else 
        {
            AppContext.SetData("train", false);
            var builder = WebApplication.CreateBuilder(args);

            // Add beans
            builder.Services.AddSingleton<DocumentService>();
            builder.Services.AddSingleton<ModuleService>();

            builder.Services.AddControllers(options =>
            {
                options.Filters.Add<UncaughtExceptionFilter>(); // Register the filter
            });
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen((c) =>
            {
                c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Title = "Document health check",
                    Version = "v1"
                });
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                c.IncludeXmlComments(xmlPath);
            });

            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                foreach (Type type in assembly.GetTypes())
                {
                    if (type.GetCustomAttribute<DocumentModuleAttribute>() != null)
                    {
                        builder.Services.AddSingleton(typeof(IModule), type);
                    }
                }
            }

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
}