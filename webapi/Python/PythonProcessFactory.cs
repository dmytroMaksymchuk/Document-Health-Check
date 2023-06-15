
using System.Diagnostics;
using Newtonsoft.Json;

namespace webapi.Python;

public class PythonProcessFactory
{
    public PythonProcessFactory() {}

    public PythonProcess build(string scriptPath, params string[] arguments)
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