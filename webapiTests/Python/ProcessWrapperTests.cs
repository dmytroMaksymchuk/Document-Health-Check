using Microsoft.VisualStudio.TestTools.UnitTesting;
using webapi.Python;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using Moq;
using java.awt.print;

namespace webapi.Python.Tests
{
    [TestClass()]
    public class ProcessWrapperTests
    {
        Process process;
        ProcessWrapper sut;
        string pythonPath = "python";
        string scriptPath = "./../../../Python/test.py";

        [TestInitialize]
        public void Init()
        {
            ProcessStartInfo startinfo = new ProcessStartInfo()
            {
                FileName = pythonPath,
                Arguments = scriptPath,
                RedirectStandardInput = false,
                RedirectStandardOutput = true, // Redirect the standard output
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            process = new Process();
            process.StartInfo = startinfo;
            sut = new ProcessWrapper(process);
        }

        [TestMethod()]
        public void StartTest()
        {
            // Act
            sut.Start();

            // Assert
            Assert.IsTrue(process.StartTime != default(DateTime));
            Assert.IsFalse(process.HasExited);
        }

        [TestMethod()]
        public void WaitForExitTest()
        {
            // Arrange
            sut.Start();

            // Act
            sut.WaitForExit();

            // Assert
            Assert.IsTrue(process.HasExited);
        }

        [TestMethod()]
        public void WaitForExitAsyncTest()
        {
            // Arrange
            sut.Start();

            // Act
            var task = sut.WaitForExitAsync();
            task.Wait();

            // Assert
            Assert.IsTrue(process.HasExited);
        }

        [TestMethod()]
        public void BeginOutputReadLineTest()
        {
            // Arrange
            sut.Start();
            process.StartInfo.RedirectStandardOutput = true; // Enable redirecting the standard output
            var outputStream = new MemoryStream();
            process.OutputDataReceived += (sender, e) =>
            {
                if (e.Data != null)
                {
                    var bytes = Encoding.Default.GetBytes(e.Data + Environment.NewLine);
                    outputStream.Write(bytes, 0, bytes.Length);
                }
            };

            // Act
            sut.BeginOutputReadLine();
            process.WaitForExit();

            // Assert
            outputStream.Position = 0;
            var reader = new StreamReader(outputStream);
            var output = reader.ReadToEnd();
            Assert.AreEqual("Tested", output.Trim());
        }

        [TestMethod()]
        public void BeginErrorReadLineTest()
        {
            // Arrange
            sut.Start();
            var errorStream = new MemoryStream();
            process.ErrorDataReceived += (sender, e) =>
            {
                if (e.Data != null)
                {
                    var bytes = Encoding.Default.GetBytes(e.Data + Environment.NewLine);
                    errorStream.Write(bytes, 0, bytes.Length);
                }
            };

            // Act
            sut.BeginErrorReadLine();
            process.WaitForExit();

            // Assert
            errorStream.Position = 0;
            var reader = new StreamReader(errorStream);
            var error = reader.ReadToEnd();

            Console.WriteLine($"Error Output: '{error}'");

            Assert.IsTrue(string.IsNullOrEmpty(error), $"Error Output: '{error}'");
        }

        [TestMethod()]
        public void CloseTest()
        {
            sut.Start();

            sut.Close();

        }

        [TestMethod()]
        public void DisposeTest()
        {
            sut.Start();
            sut.Dispose();
        }
    }
}