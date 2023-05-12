using webapi.DocumentModule;
namespace webapi.Services
{
    public class ModuleService
    {
        private List<IModule> modules; 

        public ModuleService() {
            Type[] classNames = AppDomain.CurrentDomain.GetAssemblies()
                                                       .SelectMany(t => t.GetTypes()
                                                       .Where(t => t.IsClass && t.Namespace != null && 
                                                                                t.Namespace.StartsWith("webapi.DocumentModule.Implementations"))).ToArray();

            modules = classNames.Select(t => (IModule)Activator.CreateInstance(t)).ToList();
        }
        
        public void Train(List<String> toBeTrained)
        {
            var selectedModules = modules.Where(x => toBeTrained.Contains(x.GetName())).ToList();
            selectedModules.ForEach(t => {
                t.Train();
            });
        }
    }
}
