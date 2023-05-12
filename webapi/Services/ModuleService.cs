using webapi.DocumentModule;
using webapi.FeatureExtractors;

namespace webapi.Services;

    public class ModuleService
    {
    public HashSet<IModule> _availableModules { get; }

    public ModuleService()
    {
        this._availableModules = FindAvailableModules();
    }

    // Gets all the available implemented modules via reflection
    private HashSet<IModule> FindAvailableModules()
    {
            Type[] classNames = AppDomain.CurrentDomain.GetAssemblies()
                                                       .SelectMany(t => t.GetTypes()
                .Where(t => t.IsClass && t.Namespace != null && t.Namespace.StartsWith("webapi.DocumentModule.Implementations"))).ToArray();

        var listOfModules = classNames.Select(t => (IModule) Activator.CreateInstance(t));
        return listOfModules.ToHashSet();
    }

    private List<(IModule, decimal)> SelectModules(Dictionary<String, decimal> moduleWeights)
    {
        List<(IModule, decimal)> res = new List<(IModule, decimal)> ();
        foreach (IModule module in _availableModules)
        {
            if (moduleWeights.ContainsKey(module.name))
            {
                res.Add(module.name, moduleWeights.GetValueOrDefault(module.name));
            }
        }

        return res;
        }
        
       
    public ModuleResponse EvaluateDocument(DocumentParser parser, Dictionary<String, decimal> moduleWeights)
    {
        List<(IModule, decimal)> modules = SelectModules(moduleWeights);
        IEnumerable<(ModuleResponse, decimal)> scores = modules.Select(x => (x.Item1.Evaluate(parser), x.Item2));

        List<ModuleResponse> moduleResponses = new List<ModuleResponse>();
        foreach (var score in scores)
        {
            // TODO create final moduleResponse
        }


        return new ModuleResponse();
    }

    public void Train(List<String> toBeTrained)
    {
        var selectedModules = modules.Where(x => toBeTrained.Contains(x.GetName())).ToList();
        selectedModules.ForEach(t => {
            t.Train();
        });
    }
