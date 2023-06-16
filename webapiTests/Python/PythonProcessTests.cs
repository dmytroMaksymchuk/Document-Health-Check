using jdk.nashorn.@internal.parser;
using webapi.Python;
using Moq;
using Newtonsoft.Json;
using webapi.Exceptions;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace webapiTests.Python;

[TestClass()]
public class PythonProcessTests
{

    [TestMethod]
    public void StartShouldSetProcessPropertiesAndStart()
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
    public void StartShouldInvokeProcessStart()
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
    public void HandleScriptExitShouldThrowPythonScriptException()
    {
        // Arrange
        var mockProcess = new Mock<ProcessWrapper>(null);
        mockProcess.Setup(p => p.ExitCode).Returns(1);
        var pythonProcess = new PythonProcess(mockProcess.Object);
        pythonProcess.HandlePythonError("Error message");

        // Act & Assert
        var ex = Assert.ThrowsException<PythonScriptException>(() => {
            pythonProcess.HandleScriptExit();
        });
        Assert.IsNotNull(ex);
        Assert.AreEqual("Error message", ex.Message);

    }

    [TestMethod]
    public void DisposeTest()
    {
        var mockProcess = new Mock<ProcessWrapper>(null);
        var pythonProcess = new PythonProcess(mockProcess.Object);

        pythonProcess.Dispose();

        mockProcess.Verify(x => x.Dispose(), Times.Once);
    }

    [TestMethod]
    public void HandlePythonOutputTests()
    {
        var mockProcess = new Mock<ProcessWrapper>(null);
        var pythonProcess = new PythonProcess(mockProcess.Object);

        pythonProcess.Start();
        pythonProcess.HandlePythonOutput("79");

        Assert.AreEqual("79", pythonProcess.OutputBuffer);

        pythonProcess.HandlePythonOutput("");

        Assert.AreEqual("79", pythonProcess.OutputBuffer);

        pythonProcess.HandlePythonOutput(null);

        Assert.AreEqual("79", pythonProcess.OutputBuffer);
    }

    [TestMethod]
    public void StopTest()
    {
        var mockProcess = new Mock<ProcessWrapper>(null);
        var pythonProcess = new PythonProcess(mockProcess.Object);
        mockProcess.Setup(x => x.StandardInput).Returns(new StreamWriter(Stream.Null));

        pythonProcess.Stop();

        mockProcess.Verify(x => x.StandardInput, Times.Once);
        mockProcess.Verify(x => x.WaitForExit(), Times.Once);
    }

    [TestMethod]
    public void GetIntFromOutputTest()
    {
        string time = @"{ ""Time"": ""2015-10-28T14:05:22.0091621+00:00"" }";
        string timeHere = """
            {
              "Time": "2015-10-28T15:05:22.0091621+01:00"
            }
            """;

        var mockProcess = new Mock<ProcessWrapper>(null);
        var pythonProcess = new PythonProcess(mockProcess.Object)
        {
            OutputBuffer = time
        };

        var result = pythonProcess.GetFromOutput<object>();

        Assert.AreEqual(timeHere, result.ToString());
        Assert.AreEqual(pythonProcess.OutputBuffer, "");
    }

    [TestMethod]
    public void GetNothingExceptionOutputTest()
    {
        var mockProcess = new Mock<ProcessWrapper>(null);
        var pythonProcess = new PythonProcess(mockProcess.Object)
        {
            OutputBuffer = ""
        };

        var ex = Assert.ThrowsException<ArgumentException>(() =>
        {
            pythonProcess.GetFromOutput<long>();
        });

        Assert.IsNotNull(ex);
        Assert.AreEqual("Cannot convert empty output to Object", ex.Message);
    }

    [TestMethod]
    public void GetNullExceptionOutputTest()
    {
        var mockProcess = new Mock<ProcessWrapper>(null);
        var pythonProcess = new PythonProcess(mockProcess.Object);

        var ex = Assert.ThrowsException<ArgumentException>(() =>
        {
            pythonProcess.GetFromOutput<long>();
        });

        Assert.IsNotNull(ex);
        Assert.AreEqual("Cannot convert empty output to Object", ex.Message);
    }

    [TestMethod]
    public async Task ReadTest()
    {
        string time = @"{ ""Time"": ""2015-10-28T14:05:22.0091621+00:00"" }";
        string timeHere = """
            {
              "Time": "2015-10-28T15:05:22.0091621+01:00"
            }
            """;

        var mockProcess = new Mock<ProcessWrapper>(null);
        var pythonProcess = new PythonProcess(mockProcess.Object)
        {
            OutputBuffer = ""
        };

        var async = pythonProcess.Read<object>();
        pythonProcess.HandlePythonOutput(time);
        await async;

        Assert.AreEqual(timeHere, async.Result.ToString());
        Assert.AreEqual(pythonProcess.OutputBuffer, "");
    }

    [TestMethod]
    public void WriteTest()
    {
        var mockProcess = new Mock<ProcessWrapper>(null);
        var pythonProcess = new PythonProcess(mockProcess.Object);
        mockProcess.Setup(x => x.StandardInput).Returns(new StreamWriter(Stream.Null));

        pythonProcess.Write("kek");

        mockProcess.Verify(x => x.StandardInput, Times.Once);
    }
}