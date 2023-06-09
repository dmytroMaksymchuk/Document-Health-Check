using System.Reflection;
using webapi.Attributes;
using webapi.Data.DTO;
using webapi.DocumentModule;
using webapi.DocumentParsers;
using webapi.Exceptions;

namespace webapi.Services;

/// <summary>
/// Service handling the business logic behind the api endpoints of the ModuleController and evaluating a document
/// </summary>
public class ModuleService
{
    /// <summary>
    /// Set of all available modules
    /// </summary>
    public virtual HashSet<IModule> AvailableModules { get; set; }

    /// <summary>
    /// constant of 0.01 used as a percentile
    /// </summary>
    public static readonly decimal Percentile = new decimal(0.01);

    /// <summary>
    /// Constructor for the moduleService
    /// Finds all available modules on startup of the service
    /// </summary>
    public ModuleService()
    {
        AvailableModules = FindAvailableModules();
    }

    /// <summary>
    /// Finds all available modules in the directory via reflection.
    /// A module is a class that implements the IModule interface and has the DocumentModule Attribute
    /// </summary>
    /// <returns>A set of the found modules</returns>
    /// <exception cref="DuplicateModuleException">When two or more modules are found with a duplicate name</exception>
    public virtual HashSet<IModule> FindAvailableModules()
    {
        HashSet<IModule> result = new HashSet<IModule>();

        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            foreach (Type type in assembly.GetTypes())
            {
                var attributes = (DocumentModuleAttribute[])type.GetCustomAttributes(typeof(DocumentModuleAttribute), false);
                if (attributes != null && attributes.Length > 0)
                {
                    result.Add((IModule) Activator.CreateInstance(type));
                }
            }
        }

        if (result.Count != result.Select(x => x.Name).Distinct().Count())
        {
            throw new DuplicateModuleException("Found multiple modules with the same name");
        }

        return result;
    }

    /// <summary>
    /// Checks the moduleWeights for discrepancies
    /// </summary>
    /// <param name="moduleWeights">The moduleWeights to check</param>
    /// <exception cref="EmptyModuleWeightsException">When no modules were selected</exception>
    /// <exception cref="IllegalWeightException">When a weight of a module exceed 100 or is below 0</exception>
    /// <exception cref="IncorrectWeightTotalException">When the total added up weights is not equal to 100</exception>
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

    /// <summary>
    /// Selects the modules to evaluate a document with the weight per specific module
    /// </summary>
    /// <param name="moduleWeights">The names of the modules to select and their weights</param>
    /// <returns>A list of tuples where a module is paired with their weighted contribution to the final total</returns>
    /// <exception cref="ModuleNotFoundException">When a module could not be found in the available modules</exception>
    public List<(IModule, decimal)> SelectModules(Dictionary<string, decimal> moduleWeights)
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
            List<string> notFoundNames = notFoundModules.ToList();
            if (notFoundNames.Count() == 1)
            {
                throw new ModuleNotFoundException("Module with name: '" + notFoundNames[0] + "' was not found");
            }
            throw new ModuleNotFoundException("Modules with names: [" + string.Join(", ", notFoundNames) + "] were not found");
        }

        return res;
    }

    /// <summary>
    /// Evaluates a document on the selected modules
    /// </summary>
    /// <param name="parser">The parser holding the to be evaluated document</param>
    /// <param name="moduleWeights">The modules that need to be selected and their weights</param>
    /// <returns>A ModuleResponse holding the total score and the scores and metrics for
    /// all modules used for evaluating the document</returns>
    public virtual ModuleResponse EvaluateDocument(DocumentParser parser, Dictionary<string, decimal> moduleWeights)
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

        return new ModuleResponse("Total", total, moduleResponses, null);
    }

    /// <summary>
    /// Trains the selected modules if they have a machine learning model
    /// </summary>
    /// <param name="toBeTrained">The desired modules to train</param>
    public void Train(List<string> toBeTrained)
    {
        var selectedModules = AvailableModules.Where(x => toBeTrained.Contains(x.Name)).ToList();
        selectedModules.ForEach(t => { t.Train(); });
    }
}
