using webapi.Controllers;
using webapi.Services;
using webapi.DocumentModule;
using webapi.Data;
using Microsoft.EntityFrameworkCore;
using webapi.FeatureExtractors;


class Program
{
    static void Main(string[] args)
    {
        if (args.Length > 0 && args[0].Equals("train"))
        {
            var moduleService = new ModuleService(null);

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
            builder.Services.AddTransient<DocumentService>();
            builder.Services.AddTransient<Mrc2Context>();
            builder.Services.AddTransient<FeatureExtractorService>();

            builder.Services.AddDbContext<Mrc2Context>(options => options.UseSqlite(builder.Configuration.GetConnectionString("mrc2db")));

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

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
