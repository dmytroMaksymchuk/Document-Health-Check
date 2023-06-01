using webapi.Services;
using webapi.Data;
using Microsoft.EntityFrameworkCore;
using DocumentFormat.OpenXml.EMMA;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length > 0 && args[0].Equals("train"))
        {
            var moduleService = new ModuleService();

            var toBeTrained = args.Skip(1).ToList();
            moduleService.Train(toBeTrained);
            
            //this field is accesible from anywhere in the application in case information about the context is needed.
            AppContext.SetData("train", true);
        }
        else 
        {
            AppContext.SetData("train", false);
            var builder = WebApplication.CreateBuilder(args);

            // Add beans
            builder.Services.AddSingleton<DocumentService>();
            builder.Services.AddSingleton<ModuleService>();
            builder.Services.AddSingleton<PythonScriptService>();
            builder.Services.AddTransient<Mrc2Context>();

            builder.Services.AddDbContext<Mrc2Context>(options => options.UseSqlite(builder.Configuration.GetConnectionString("mrc2db")));

            builder.Services.AddControllers();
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
            
            // Add beans
            builder.Services.AddTransient<DocumentService>();
            builder.Services.AddTransient<ModuleService>();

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
