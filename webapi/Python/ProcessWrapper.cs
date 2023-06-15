using System.Diagnostics;

namespace webapi.Python
{
    using Microsoft.AspNetCore.Components.Web.Virtualization;
    using System;
    using System.Diagnostics;

    public class ProcessWrapper
    {
        private Process process;

        public ProcessWrapper(Process process)
        {
            this.process = process;
        }

        public virtual string FileName
        {
            get { return process.StartInfo.FileName; }
            set { process.StartInfo.FileName = value; }
        }

        public virtual string Arguments
        {
            get { return process.StartInfo.Arguments; }
            set { process.StartInfo.Arguments = value; }
        }

        public virtual string WorkingDirectory
        {
            get { return process.StartInfo.WorkingDirectory; }
            set { process.StartInfo.WorkingDirectory = value; }
        }

        public virtual bool RedirectStandardOutput
        {
            get { return process.StartInfo.RedirectStandardOutput; }
            set { process.StartInfo.RedirectStandardOutput = value; }
        }

        public virtual bool RedirectStandardError
        {
            get { return process.StartInfo.RedirectStandardError; }
            set { process.StartInfo.RedirectStandardError = value; }
        }

        public virtual bool UseShellExecute
        {
            get { return process.StartInfo.UseShellExecute; }
            set { process.StartInfo.UseShellExecute = value; }
        }

        public virtual int ExitCode
        {
            get { return process.ExitCode; }
        }

        public virtual event EventHandler Exited
        {
            add { process.Exited += value; }
            remove { process.Exited -= value; }
        }

        public virtual event DataReceivedEventHandler OutputDataReceived
        {
            add { process.OutputDataReceived += value; }
            remove { process.OutputDataReceived -= value; }
        }

        public virtual event DataReceivedEventHandler ErrorDataReceived
        {
            add { process.ErrorDataReceived += value; }
            remove { process.ErrorDataReceived -= value; }
        }

        public virtual void Start()
        {
            process.Start();
        }

        public virtual void WaitForExit()
        {
            process.WaitForExit();
        }

        public virtual Task WaitForExitAsync()
        {
            var tcs = new TaskCompletionSource<object>();
            process.EnableRaisingEvents = true;
            process.Exited += (sender, e) => tcs.TrySetResult(null);
            return tcs.Task;
        }

        public virtual void BeginOutputReadLine()
        {
            process.BeginOutputReadLine();
        }

        public virtual void BeginErrorReadLine()
        {
            process.BeginErrorReadLine();
        }

        public virtual StreamWriter StandardInput
        {
            get { return process.StandardInput; }
        }

        public virtual void Close()
        {
            process.Close();
        }

        public virtual void Dispose()
        {
            process.Dispose();
        }
    }
}
