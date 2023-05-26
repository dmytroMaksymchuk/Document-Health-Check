using com.sun.tools.@internal.ws.processor.model;
using webapi.Data;
using webapi.Data.DTO;
using webapi.DocumentModule;
using webapi.Exceptions;
using String = System.String;

namespace webapi.Services;

public class ModuleService
{
    public virtual HashSet<IModule> AvailableModules { get; set; }

    public decimal Percentile = new decimal(0.01);

    private const String _moduleDirectory = "webapi.DocumentModule.Implementations";

    public ModuleService()
    {
        AvailableModules = FindAvailableModules();
    }

    // Gets all the available implemented modules via reflection
    public HashSet<IModule> FindAvailableModules()
    {
        Type[] classNames = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(t => t.GetTypes()
                .Where(t => t.IsClass && t.Namespace != null &&
                            t.Namespace.StartsWith(_moduleDirectory) &&
                            t.Name.EndsWith("Module") 
                )).ToArray();

        var listOfModules = classNames.Select(t => (IModule) Activator.CreateInstance(t));
        IEnumerable<String> moduleNames = listOfModules.Select(x => x.Name);
        if (moduleNames.Count() != moduleNames.ToHashSet().Count)
        {
            throw new DuplicateModuleException("Found multiple modules with the same name");
        }

        return listOfModules.ToHashSet();
    }

    private static void CheckModuleWeights(Dictionary<string, decimal> moduleWeights)
    {
        if (moduleWeights.Count == 0)
        {
            throw new EmptyModuleWeightsException("No modules to evaluate were given");
        }

        decimal total = 0;
        foreach (decimal weight in moduleWeights.Values)
        {
            if (weight < 0 || weight > 100)
            {
                throw new IllegalWeightException("Given weight is not allowed: " + weight);
            }
            total += weight;
        }

        if (!total.Equals(100))
        {
            throw new IncorrectWeightTotalException("Weights of all modules do not add up to 100, total was: " + total);
        }
    }

    public List<(IModule, decimal)> SelectModules(Dictionary<String, decimal> moduleWeights)
    {
        CheckModuleWeights(moduleWeights);

        List<(IModule, decimal)> res = new List<(IModule, decimal)>();
        foreach (IModule module in AvailableModules)
        {
            if (moduleWeights.ContainsKey(module.Name))
            {
                res.Add((module, moduleWeights.GetValueOrDefault(module.Name)));
            }
        }

        if (res.Count != moduleWeights.Count)
        {
            IEnumerable<string> notFoundModules = moduleWeights.Keys.Except(res.Select(x => x.Item1.Name));
            List<String> notFoundNames = notFoundModules.ToList();
            if (notFoundNames.Count() == 1)
            {
                throw new ModuleNotFoundException("Module with name: '" + notFoundNames[0] + "' was not found");
            }
            throw new ModuleNotFoundException("Modules with names: [" + string.Join(", ", notFoundNames) + "] were not found");
        }

        return res;
    }


    public virtual ModuleResponse EvaluateDocument(DocumentParser parser, Dictionary<String, decimal> moduleWeights)
    {
        List<(IModule, decimal)> modules = SelectModules(moduleWeights);
        IEnumerable<(ModuleResponse, decimal)> results = modules.Select(x => (x.Item1.Evaluate(parser), x.Item2));

        decimal total = 0;
        List<ModuleResponse> moduleResponses = new List<ModuleResponse>();
        foreach (var result in results)
        {
            moduleResponses.Add(result.Item1);
            total += result.Item1.Score * (result.Item2 * Percentile);
        }

        // Make sure total is in bounds
        if (total < 0)
        {
            total = 0;
        }
        if (total > 100)
        {
            total = 100;
        }

        return new ModuleResponse("Total", total, moduleResponses);
    }

    public void Train(List<String> toBeTrained)
    {
        var selectedModules = AvailableModules.Where(x => toBeTrained.Contains(x.Name)).ToList();
        selectedModules.ForEach(t => { t.Train(); });
    }
}
