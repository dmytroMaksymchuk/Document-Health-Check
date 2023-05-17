using webapi.Data;
using webapi.DocumentModule;
using webapi.FeatureExtractors;

namespace webapi.Services;

public class ModuleService
{
    public virtual HashSet<IModule> AvailableModules { get; set; }

    public FeatureExtractorService Ft;

    public decimal Percentile = new decimal(0.01);

    private const String _moduleDirectory = "webapi.DocumentModule.Implementations";

    public ModuleService(FeatureExtractorService Ft)
    {
        this.Ft = Ft;
        AvailableModules = FindAvailableModules();
    }

    // Gets all the available implemented modules via reflection
    private HashSet<IModule> FindAvailableModules()
    {
        Type[] classNames = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(t => t.GetTypes()
                .Where(t => t.IsClass && t.Namespace != null &&
                            t.Namespace.StartsWith(_moduleDirectory) &&
                            t.Name.EndsWith("Module") 
                )).ToArray();

        var listOfModules = classNames.Select(t => (IModule) Activator.CreateInstance(t));
        return listOfModules.ToHashSet();
    }

    public List<(IModule, decimal)> SelectModules(Dictionary<String, decimal> moduleWeights)
    {
        List<(IModule, decimal)> res = new List<(IModule, decimal)>();
        foreach (IModule module in AvailableModules)
        {
            if (moduleWeights.ContainsKey(module.Name))
            {
                res.Add((module, moduleWeights.GetValueOrDefault(module.Name)));
            }
        }

        return res;
    }


    public virtual ModuleResponse EvaluateDocument(DocumentParser parser, Dictionary<String, decimal> moduleWeights)
    {
        List<(IModule, decimal)> modules = SelectModules(moduleWeights);
        IEnumerable<(ModuleResponse, decimal)> results = modules.Select(x => (x.Item1.Evaluate(parser, Ft), x.Item2));

        decimal total = 0;
        List<ModuleResponse> moduleResponses = new List<ModuleResponse>();
        foreach (var result in results)
        {
            moduleResponses.Add(result.Item1);
            total += result.Item1.Score * (result.Item2 * Percentile);
        }

        return new ModuleResponse("Total", total, moduleResponses);
    }

    public void Train(List<String> toBeTrained)
    {
        var selectedModules = AvailableModules.Where(x => toBeTrained.Contains(x.Name)).ToList();
        selectedModules.ForEach(t => { t.Train(); });
    }
}
