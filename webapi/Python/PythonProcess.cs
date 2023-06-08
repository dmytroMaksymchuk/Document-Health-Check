using System.Diagnostics;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using webapi.Exceptions;

namespace webapi.Python
{
    /// <summary>
    /// This class represents and manages a python process. 
    /// You can use it to run and interact with python scripts.
    /// 
    /// <example>
    /// Since it implements IDisposable interface you can use the <c>using</c> keyword.
    /// For scripts that are not interactive use it like this:
    /// <code>
    /// using PythonProcess p = new PythonProcess(path_to_script, arg1, arg2);
    /// p.Start().Wait(timeout);
    /// String res = p.GetFromOutput<String>();
    /// </code>
    /// If you want to use an interactive process:
    /// <code>
    /// using PythonProcess p = new PythonProcess(path_to_script, arg1, arg2);
    /// p.Start();
    /// String res = p.Interact<String>("Hello from C#");
    /// </code>
    /// </example>
    /// </summary>
    public class PythonProcess: IDisposable
    {
        private Process process;

        private string outputBuffer;
        private string errorBuffer;
        private AutoResetEvent finishedResponding;

        public PythonProcess(Process process)
        {
            this.process = process;
            this.finishedResponding = new AutoResetEvent(false);
        }

        /// <summary>
        /// Factory method to create a Python Process
        /// </summary>
        /// <param name="scriptPath">path to the python script file</param>
        /// <param name="arguments">give program arguments to the python script</param>
        /// <returns>A PythonProcess object that can run the specified script</returns>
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

        /// <summary>
        /// Runs the python process
        /// </summary>
        /// <returns>A Task that completes when the process exits</returns>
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

        /// <summary>
        /// Performs Interaction with the python script. 
        /// This consists of one Write operation and then a blocking Read operation, meaning that it will wait for the process to output a line before it returns.
        /// </summary>
        /// <typeparam name="TResult">Type of the object returned by the script</typeparam>
        /// <param name="args">arguments to write to the script stdin</param>
        /// <returns>The serialized object from the script's response</returns>
        public TResult? Interact<TResult>(params Object[] args)
        {
            Write(args);
            return Read<TResult>().Result;
        }

        /// <summary>
        /// Write to the process' stdin
        /// </summary>
        /// <param name="args">Objects that will be serialized to json and sent to the process' stdin</param>
        public void Write(params Object[] args)
        {
            var input = args.Aggregate("", (acc, cur) => acc + " " + JsonConvert.SerializeObject(cur));

            StreamWriter standardInput = process.StandardInput;
            standardInput.WriteLine(input);
            standardInput.Flush();
        }

        /// <summary>
        /// Performs an async Read of the process' stdout stream. Reading ends when the process outputs a new line.
        /// </summary>
        /// <typeparam name="TResult">Type of the object read from stdout</typeparam>
        /// <returns>A task that will complete once the object is read from stdout</returns>
        public Task<TResult?> Read<TResult>()
        {
            return Task.Run(() =>
            {
                finishedResponding.WaitOne();
                return GetFromOutput<TResult>();
            });
        }

        /// <summary>
        /// Manually close the python process by sending the 'quit' message
        /// </summary>
        public void Stop()
        {
            StreamWriter standardInput = process.StandardInput;
            standardInput.WriteLine("quit");
            standardInput.Flush();
            process.WaitForExit();
        }

        /// <summary>
        /// Utility method to serialize the contents of the buffer. After serialization the buffer is emptied.
        /// </summary>
        /// <typeparam name="T">Type of the object to serialize to</typeparam>
        /// <returns>The serialized object</returns>
        /// <exception cref="ArgumentException">Thrown when buffer is empty</exception>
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

        /// <summary>
        /// Disposes the process and the closes the monitoring of the process' stdout
        /// </summary>
        public void Dispose()
        {
            process.Dispose();
            finishedResponding.Dispose();
        }
    }
}
