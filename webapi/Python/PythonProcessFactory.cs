using System.Diagnostics;
using Newtonsoft.Json;

namespace webapi.Python;

/// <summary>
/// Factory for easily creating python processes ou of python script files
/// </summary>
public class PythonProcessFactory
{
    /// <summary>
    /// Constructor for the PythonProcessFactory
    /// </summary>
    public PythonProcessFactory() {}

    /// <summary>
    /// Creates a ew python process from the given python script
    /// </summary>
    /// <param name="scriptPath">The location of where the to be executed python script is stored</param>
    /// <param name="arguments">The arguments of the python script</param>
    /// <returns>A python instance</returns>
    public virtual PythonProcess Build(string scriptPath, params string[] arguments)
    {
        string pythonPath = "py";
        scriptPath = arguments.Aggregate(scriptPath, (acc, cur) => acc + " " + JsonConvert.SerializeObject(cur));

        ProcessStartInfo startInfo = new ProcessStartInfo()
        {
            FileName = pythonPath,
            Arguments = scriptPath,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        Process process = new Process();
        process.StartInfo = startInfo;

        return new PythonProcess(new ProcessWrapper(process));
    }
}
