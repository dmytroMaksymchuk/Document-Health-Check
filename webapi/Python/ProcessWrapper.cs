namespace webapi.Python;

using System;
using System.Diagnostics;

/// <summary>
/// Wrapper around a process for accessibility and testing purposes
/// </summary>
public class ProcessWrapper
{
    /// <summary>
    /// The wrapped process
    /// </summary>
    private Process process;

    /// <summary>
    /// Constructor for the process wrapper
    /// </summary>
    /// <param name="process"></param>
    public ProcessWrapper(Process process)
    {
        this.process = process;
    }

    /// <summary>
    /// Property for the fileName of where the process code is stored
    /// </summary>
    public virtual string FileName
    {
        get { return process.StartInfo.FileName; }
        set { process.StartInfo.FileName = value; }
    }

    /// <summary>
    /// Property of the arguments of the process
    /// </summary>
    public virtual string Arguments
    {
        get { return process.StartInfo.Arguments; }
        set { process.StartInfo.Arguments = value; }
    }

    /// <summary>
    /// Property of the workingDirectoory of the process
    /// </summary>
    public virtual string WorkingDirectory
    {
        get { return process.StartInfo.WorkingDirectory; }
        set { process.StartInfo.WorkingDirectory = value; }
    }

    /// <summary>
    /// Property for the redirection of the standard output of the process
    /// </summary>
    public virtual bool RedirectStandardOutput
    {
        get { return process.StartInfo.RedirectStandardOutput; }
        set { process.StartInfo.RedirectStandardOutput = value; }
    }

    /// <summary>
    /// Property for the redirection of the standard error output of the process
    /// </summary>
    public virtual bool RedirectStandardError
    {
        get { return process.StartInfo.RedirectStandardError; }
        set { process.StartInfo.RedirectStandardError = value; }
    }

    /// <summary>
    /// Property for setting and getting if the process should use a shell for execution
    /// </summary>
    public virtual bool UseShellExecute
    {
        get { return process.StartInfo.UseShellExecute; }
        set { process.StartInfo.UseShellExecute = value; }
    }

    /// <summary>
    /// Property for getting the ExitCode of the process
    /// </summary>
    public virtual int ExitCode
    {
        get { return process.ExitCode; }
    }

    /// <summary>
    /// Property for adding and removing to the amount of times the process exited
    /// </summary>
    public virtual event EventHandler Exited
    {
        add { process.Exited += value; }
        remove { process.Exited -= value; }
    }

    /// <summary>
    /// Property for adding and removing the amount of data that the process received
    /// </summary>
    public virtual event DataReceivedEventHandler OutputDataReceived
    {
        add { process.OutputDataReceived += value; }
        remove { process.OutputDataReceived -= value; }
    }

    /// <summary>
    /// Property for adding and removing the amount of errorData that the process received
    /// </summary>
    public virtual event DataReceivedEventHandler ErrorDataReceived
    {
        add { process.ErrorDataReceived += value; }
        remove { process.ErrorDataReceived -= value; }
    }

    /// <summary>
    /// Starts the process
    /// </summary>
    public virtual void Start()
    {
        process.Start();
    }

    /// <summary>
    /// Instructs the process to wait until its associated processes to exit
    /// </summary>
    public virtual void WaitForExit()
    {
        process.WaitForExit();
    }

    /// <summary>
    /// Instructs the process to wait until its associated processes to exit asynchronously
    /// </summary>
    /// <returns>The waiting asynchronous operation</returns>
    public virtual Task WaitForExitAsync()
    {
        var tcs = new TaskCompletionSource<object>();
        process.EnableRaisingEvents = true;
        process.Exited += (sender, e) => tcs.TrySetResult(null);
        return tcs.Task;
    }

    /// <summary>
    /// Instructs the process to begin with reading its outputLine
    /// </summary>
    public virtual void BeginOutputReadLine()
    {
        process.BeginOutputReadLine();
    }

    /// <summary>
    /// Instructs the process to begin with reading its errorLine
    /// </summary>
    public virtual void BeginErrorReadLine()
    {
        process.BeginErrorReadLine();
    }

    /// <summary>
    /// Property of the standard output of the process that is a StreamWriter
    /// </summary>
    public virtual StreamWriter StandardInput
    {
        get { return process.StandardInput; }
    }

    /// <summary>
    /// Frees all the resources of the process
    /// </summary>
    public virtual void Close()
    {
        process.Close();
    }

    /// <summary>
    /// Disposes of the process and releases all the resources of the process
    /// </summary>
    public virtual void Dispose()
    {
        process.Dispose();
    }
}