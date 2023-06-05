using Newtonsoft.Json.Linq;
using System.Diagnostics;
using Newtonsoft.Json;
using webapi.Exceptions;

namespace webapi.Services
{
    public class PythonScriptService
    {

        private string pythonOutput = ""; // Variable to store the output from the Python script
        private string errorBuffer = "";

        public string PythonOutput
        {
            get { return pythonOutput; }
        }

        public void InvokePythonScript(string scriptPath, params string[] arguments)
        {
            string pythonPath = "py";
            scriptPath = arguments.Aggregate(scriptPath, (acc, cur) => acc + " " + JsonConvert.SerializeObject(cur));

            ProcessStartInfo startInfo = new ProcessStartInfo()
            {
                FileName = pythonPath,
                Arguments = scriptPath,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (Process process = new Process())
            {
                this.pythonOutput = "";
                process.StartInfo = startInfo;
                process.OutputDataReceived += (sender, e) => HandlePythonOutput(e.Data);
                process.ErrorDataReceived += (sender, e) => HandlePythonError(e.Data);

                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                process.WaitForExit();

                if (!string.IsNullOrEmpty(errorBuffer))
                    throw new PythonScriptException(errorBuffer);
            }

        }

        public T? GetFromOutput<T>()
        {
            if (string.IsNullOrEmpty(this.pythonOutput))
                throw new ArgumentException("Cannot convert empty output to Object");

            return JObject.Parse(this.pythonOutput).ToObject<T>();
        }
        
        public string GetRawOutput()
        {
            
            this.pythonOutput = this.pythonOutput.Replace('.', ',');
            return this.pythonOutput;
        }

        private void HandlePythonOutput(string output)
        {
            if (!string.IsNullOrEmpty(output))
            {
                pythonOutput += output;
            }
        }

        private void HandlePythonError(string error)
        {
            if (!string.IsNullOrEmpty(error))
                errorBuffer += error;
        }

    }
}

