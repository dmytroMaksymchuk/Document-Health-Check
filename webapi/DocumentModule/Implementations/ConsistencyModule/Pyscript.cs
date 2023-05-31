using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Diagnostics;
using com.sun.tools.javac.util;
using com.sun.xml.@internal.fastinfoset.vocab;
using DocumentFormat.OpenXml.ExtendedProperties;
using java.lang;
using javax.management.loading;
using Newtonsoft.Json;
using opennlp.tools.tokenize;
using Python.Runtime;
using sun.security.krb5.@internal.tools;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Text.RegularExpressions;
using TorchSharp;
using TorchSharp.Modules;
using webapi.Data.DTO;
using webapi.DocumentModule.Abstract.TorchSharp;
using static TorchSharp.torch;
using static TorchSharp.torch.nn;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using DocumentFormat.OpenXml.Math;

namespace webapi.DocumentModule.Implementations.ConsistencyModule
{
    public class Pyscript
    {
        private string pythonOutput = ""; // Variable to store the output from the Python script

        public string PythonOutput
        {
            get { return pythonOutput; }
        }

        public void InvokePythonPreprocessing(string path)
        {
            string pythonPath = "py";
            string scriptPath = path;

            ProcessStartInfo startInfo = new ProcessStartInfo()
            {
                FileName = pythonPath,
                Arguments = scriptPath,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (System.Diagnostics.Process process = new System.Diagnostics.Process())
            {
                process.StartInfo = startInfo;
                process.OutputDataReceived += (sender, e) => HandlePythonOutput(e.Data);
                process.ErrorDataReceived += (sender, e) => HandlePythonError(e.Data);

                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                process.WaitForExit();
            }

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
            // Handle any errors from the Python script if needed
        }

    }
}
