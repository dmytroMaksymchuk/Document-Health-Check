using System.Diagnostics;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using webapi.Exceptions;

namespace webapi.Python
{
    public class PythonProcess: IDisposable
    {
        //private static string ResponseTerminator = "";
        private Process process;

        private string outputBuffer;
        private string errorBuffer;
        private AutoResetEvent finishedResponding;

        public PythonProcess(Process process)
        {
            this.process = process;
            this.finishedResponding = new AutoResetEvent(false);
        }

        public static PythonProcess createProcess(string scriptPath, params string[] arguments)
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

            return new PythonProcess(process);
        }

        public Task Start()
        {
            process.OutputDataReceived += (sender, e) => HandlePythonOutput(e.Data);
            process.ErrorDataReceived += (sender, e) => HandlePythonError(e.Data);
            process.Exited += (sender, e) => HandleScriptExit();
            
            outputBuffer = "";
            errorBuffer = "";

            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            return process.WaitForExitAsync();
        }

        public TResult? Interact<TResult>(params Object[] args)
        {
            Write(args);
            return Read<TResult>().Result;
        }

        public void Write(params Object[] args)
        {
            var input = args.Aggregate("", (acc, cur) => acc + " " + JsonConvert.SerializeObject(cur));

            StreamWriter standardInput = process.StandardInput;
            standardInput.WriteLine(input);
            standardInput.Flush();
        }

        public Task<TResult?> Read<TResult>()
        {
            return Task.Run(() =>
            {
                finishedResponding.WaitOne();
                return GetFromOutput<TResult>();
            });
        }

        public void Stop()
        {
            StreamWriter standardInput = process.StandardInput;
            standardInput.WriteLine("quit");
            standardInput.Flush();
            process.WaitForExit();
        }

        public T? GetFromOutput<T>()
        {
            if (string.IsNullOrEmpty(outputBuffer))
                throw new ArgumentException("Cannot convert empty output to Object");

            T? returnObj = JObject.Parse(outputBuffer).ToObject<T>();
            outputBuffer = "";
            return returnObj;
        }

        private void HandlePythonOutput(string output)
        {
            Console.WriteLine("#" + output);
            if (!string.IsNullOrEmpty(output))
            { 
                outputBuffer += output;
                finishedResponding.Set();
            }
        }

        private void HandlePythonError(string error)
        {
            if (!string.IsNullOrEmpty(error))
            {
                errorBuffer += error;
            }
        }

        private void HandleScriptExit()
        {
            if (process.ExitCode != 0)
            {
                throw new PythonScriptException(errorBuffer);
            }
        }

        public void Dispose()
        {
            process.Dispose();
            finishedResponding.Dispose();
        }
    }
}
