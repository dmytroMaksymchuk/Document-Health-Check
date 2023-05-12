using webapi.Controllers;
using webapi.Services;
using webapi.DocumentModule;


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

            // Add services to the container.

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

<<<<<<< webapi/Program.cs
            app.MapControllers();
=======
var list_of_modules = classNames.Select(t => (IModule)Activator.CreateInstance(t)!);
Console.WriteLine(list_of_modules.Count());
//
>>>>>>> webapi/Program.cs

            app.Run();
        }
    }
}
