using Microsoft.VisualStudio.TestTools.UnitTesting;
using webapi.Python;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using Moq;
using Newtonsoft.Json;
using webapi.Exceptions;

namespace webapi.Python.Tests
{
    [TestClass()]
    public class PythonProcessTests
    {

        [TestMethod]
        public void Start_ShouldSetProcessPropertiesAndStart()
        {
            // Arrange
            var processMock = new Mock<ProcessWrapper>(null);
            var pythonProcess = new PythonProcess(processMock.Object);

            // Act
            pythonProcess.Start();

            // Assert
            processMock.Verify(p => p.Start());
            processMock.Verify(p => p.BeginOutputReadLine());
            processMock.Verify(p => p.BeginErrorReadLine());
            processMock.Verify(p => p.WaitForExitAsync());
        }
        [TestMethod]
        public void Start_Should_Invoke_ProcessStart()
        {
            // Arrange
            var mockProcess = new Mock<ProcessWrapper>(null);
            var pythonProcess = new PythonProcess(mockProcess.Object);

            // Act
            pythonProcess.Start();

            // Assert
            mockProcess.Verify(p => p.Start(), Times.Once);
        }


        [TestMethod]
        [ExpectedException(typeof(PythonScriptException))]
        public void HandleScriptExit_Should_ThrowPythonScriptException()
        {
            // Arrange
            var mockProcess = new Mock<ProcessWrapper>(null);
            mockProcess.Setup(p => p.ExitCode).Returns(1);
            var pythonProcess = new PythonProcess(mockProcess.Object);
            pythonProcess.HandlePythonError("Error message");

            // Act & Assert
            pythonProcess.HandleScriptExit();
        }
    }
}