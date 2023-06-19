using webapi.DocumentModule;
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
            var startup = new Startup();
            startup.AddModules(services);
            IServiceProvider provider = services.BuildServiceProvider();

            var moduleService = new ModuleService(provider.GetServices<IModule>());

            var toBeTrained = args.Skip(1).ToList();
            moduleService.Train(toBeTrained);
        }
        else 
        {
            AppContext.SetData("train", false);
            var builder = WebApplication.CreateBuilder(args);
            var startup = new Startup(builder.Configuration);
            startup.ConfigureServices(builder.Services);
            var app = builder.Build();
            startup.Configure(app, builder.Environment);
        }
    }

}