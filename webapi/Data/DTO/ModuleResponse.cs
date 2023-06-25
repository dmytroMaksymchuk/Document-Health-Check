namespace webapi.Data.DTO;

/// <summary>
/// This moduleResponse is a recursive datamodel that specifies a metric or parameter as its name
/// and a score which is the value for that name. It also has a list of (sub)moduleResponses that can
/// describe submetrics on which the total score was based on.
/// </summary>
public class ModuleResponse
{
    /// <summary>
    /// Name of the parameter or metric the moduleResponse is about
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// The score of the moduleResponse
    /// </summary>
    public decimal Score { get; set; }

    /// <summary>
    /// String representing extra context to a moduleResponse.
    /// This string can be HTML and be rendered on the front-end
    /// </summary>
    public string? Response { get; set; }
    
    /// <summary>
    /// The list of subModules of the moduleResponse
    /// </summary>
    public List<ModuleResponse>? SubModules { get; set; }

    /// <summary>
    /// Constructor for a moduleResponse with an empty list of submodules
    /// </summary>
    /// <param name="name">The name of the moduleResponse</param>
    /// <param name="score">The score of the parameter that the moduleResponse describes</param>
    public ModuleResponse(string name, decimal score)
    {
        Name = name;
        Score = score;
        Response = null;
        SubModules = new List<ModuleResponse>();
    }

    /// <summary>
    /// Constructor for a moduleResponse with a given list of submodules
    /// </summary>
    /// <param name="name">The name of the moduleResponse</param>
    /// <param name="score">The score of the parameter that the moduleResponse describes</param>
    /// <param name="subModules">The list of submodules</param>
    public ModuleResponse(string name, decimal score, List<ModuleResponse> subModules)
    {
        Name = name;
        Score = score;
        Response = null;
        SubModules = subModules;
    }

    /// <summary>
    /// Constructor for a moduleResponse with a given list of submodules and feedback
    /// </summary>
    /// <param name="name">The name of the moduleResponse</param>
    /// <param name="score">The score of the parameter that the moduleResponse describes</param>
    /// <param name="subModules">The list of submodules</param>
    /// <param name="response">The string representation of the HTML that contains the feedback</param>
    public ModuleResponse(string name, decimal score, List<ModuleResponse> subModules, string response)
    {
        Name = name;
        Score = score;
        Response = response;
        SubModules = subModules;
    }

    /// <summary>
    /// Constructor for a moduleResponse with a no submodules and feedback
    /// </summary>
    /// <param name="name">The name of the moduleResponse</param>
    /// <param name="score">The score of the parameter that the moduleResponse describes</param>
    /// <param name="response">The string representation of the HTML that contains the feedback</param>
    public ModuleResponse(string name, decimal score, string response)
    {
        Name = name;
        Score = score;
        Response = response;
        SubModules = null;
    }

    /// <summary>
    /// Adds the given module to the list of submodules
    /// </summary>
    /// <param name="module">The module to add to the list of submodules</param>
    public void AddSubModule(ModuleResponse module)
    {
        SubModules.Add(module);
    }

    /// <summary>
    /// Adds a list of submodules to the list of submodules
    /// </summary>
    /// <param name="list">The list of submodules to add</param>
    public void AddSubModulesList(List<ModuleResponse> list)
    {
        SubModules.AddRange(list);
    }

    /// <summary>
    /// Removes the given submodule from the list of submodules
    /// </summary>
    /// <param name="module">The module to remove</param>
    /// <returns>A boolean indicating whether the module was successfully removed or not</returns>
    public bool RemoveSubModule(ModuleResponse module)
    {
        return SubModules.Remove(module);
    }

    /// <summary>
    /// Removes a list of moduleResponses from the submodules
    /// </summary>
    /// <param name="list">List of subModuleResponses to remove</param>
    /// <returns>An integer indicating how many subModuleResponses were removed</returns>
    public int RemoveSubModuleList(List<ModuleResponse> list)
    {
        return SubModules.RemoveAll(x => list.Contains(x));
    }

    /// <summary>
    /// Check if the other object is equal to the module response
    /// </summary>
    /// <param name="obj"> The other object to compare with</param>
    /// <returns> A boolean indicating if the object is equal to the moduleResponse or not</returns>
    public override bool Equals(object? obj)
    {
        if (obj is not ModuleResponse other)
        {
            return false;
        }

        return Name.Equals(other.Name) &&
               Score.Equals(other.Score) &&
               Response == other.Response &&
               SubModules.SequenceEqual(other.SubModules);
    }

    /// <summary>
    /// Creates a string format of a moduleResponse
    /// </summary>
    /// <returns>The string format of a moduleResponse</returns>
    public override string ToString()
    {
        StringWriter result = new StringWriter();
        result.Write("{\nname: \"");
        result.Write(Name);
        result.Write("\",\nscore: ");
        result.Write(Score);
        result.Write(",\nsubModules: [");

        int i = 1;
        foreach (ModuleResponse module in SubModules)
        {
            result.Write("\n");
            result.Write(module);
            result.Write(i != SubModules.Count ? "," : "\n");
            i++;
        }
        result.Write("]\n}");

        return result.ToString();
    }
}
