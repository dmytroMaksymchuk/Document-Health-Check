using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using webapi.Exceptions;

namespace webapi.Python;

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
/// String res = p.GetFromOutput<string>();
/// </code>
/// If you want to use an interactive process:
/// <code>
/// using PythonProcess p = new PythonProcess(path_to_script, arg1, arg2);
/// p.Start();
/// String res = p.Interact<string>("Hello from C#");
/// </code>
/// </example>
/// </summary>
public class PythonProcess: IDisposable
{
    /// <summary>
    /// Wrapper for the python process itself
    /// </summary>
    private readonly ProcessWrapper? _process;

    /// <summary>
    /// Indicates if the python process has responded or not
    /// </summary>
    private readonly AutoResetEvent? _finishedResponding;

    /// <summary>
    /// The output buffer of the python process
    /// </summary>
    internal string? OutputBuffer;

    /// <summary>
    /// The error buffer of the process
    /// </summary>
    internal string? ErrorBuffer;
    

    /// <summary>
    /// Creates a new python process
    /// </summary>
    /// <param name="process">The process that is the the running python script</param>
    public PythonProcess(ProcessWrapper process)
    {
        this._process = process;
        this._finishedResponding = new AutoResetEvent(false);
    }


    /// <summary>
    /// Runs the python process
    /// </summary>
    /// <returns>A Task that completes when the process exits</returns>
    public virtual Task Start()
    {
        _process.OutputDataReceived += (sender, e) => HandlePythonOutput(e.Data);
        _process.ErrorDataReceived += (sender, e) => HandlePythonError(e.Data);
        _process.Exited += (sender, e) => HandleScriptExit();
            
        OutputBuffer = "";
        ErrorBuffer = "";

        _process.Start();
        _process.BeginOutputReadLine();
        _process.BeginErrorReadLine();
        return _process.WaitForExitAsync();
    }

    /// <summary>
    /// Performs Interaction with the python script. 
    /// This consists of one Write operation and then a blocking Read operation, meaning that it will wait for the process to output a line before it returns.
    /// </summary>
    /// <typeparam name="TResult">Type of the object returned by the script</typeparam>
    /// <param name="args">arguments to write to the script stdin</param>
    /// <returns>The serialized object from the script's response</returns>
    public virtual TResult? Interact<TResult>(params Object[] args)
    {
        Write(args);
        return Read<TResult>().Result;
    }

    /// <summary>
    /// Write to the process' stdin
    /// </summary>
    /// <param name="args">Objects that will be serialized to json and sent to the process' stdin</param>
    public void Write(params object[] args)
    {
        var input = args.Aggregate("", (acc, cur) => acc + " " + JsonConvert.SerializeObject(cur));

        StreamWriter standardInput = _process.StandardInput;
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
            _finishedResponding.WaitOne();
            return GetFromOutput<TResult>();
        });
    }

    /// <summary>
    /// Manually close the python process by sending the 'quit' message
    /// </summary>
    public void Stop()
    {
        StreamWriter standardInput = _process.StandardInput;
        standardInput.WriteLine("quit");
        standardInput.Flush();
        _process.WaitForExit();
    }

    /// <summary>
    /// Utility method to serialize the contents of the buffer. After serialization the buffer is emptied.
    /// </summary>
    /// <typeparam name="T">Type of the object to serialize to</typeparam>
    /// <returns>The serialized object</returns>
    /// <exception cref="ArgumentException">Thrown when buffer is empty</exception>
    public T? GetFromOutput<T>()
    {
        if (string.IsNullOrEmpty(OutputBuffer))
        {
            throw new ArgumentException("Cannot convert empty output to Object");
        }

        T? returnObj = JObject.Parse(OutputBuffer).ToObject<T>();
        OutputBuffer = "";
        return returnObj;
    }

    /// <summary>
    /// Handles the output of the python process in string format
    /// Adds the output to the buffer and indicates that the python script has responded
    /// </summary>
    /// <param name="output">The output of the python process</param>
    public void HandlePythonOutput(string output)
    {
        if (!string.IsNullOrEmpty(output))
        { 
            OutputBuffer += output;
            _finishedResponding.Set();
        }
    }

    /// <summary>
    /// Handles the errors thrown by the python process in string format
    /// Adds the error to the buffer
    /// </summary>
    /// <param name="error">The error thrown by the python process</param>
    public void HandlePythonError(string error)
    {
        if (!string.IsNullOrEmpty(error))
        {
            ErrorBuffer += error;
        }
    }

    /// <summary>
    /// Handles the exiting of the python process
    /// </summary>
    /// <exception cref="PythonScriptException">When the python script has not ended normally</exception>
    public void HandleScriptExit()
    {
        if (_process.ExitCode != 0)
        {
            throw new PythonScriptException(ErrorBuffer);
        }
    }

    /// <summary>
    /// Disposes the process and the closes the monitoring of the process' stdout
    /// </summary>
    public virtual void Dispose()
    {
        _process.Dispose();
        _finishedResponding.Dispose();
    }
}
