using webapi.Python;

namespace webapiTests.Python;

[TestClass()]
public class PythonProcessFactoryTests
{
    [TestMethod()]
    public void BuildTest()
    {
        PythonProcessFactory factory = new PythonProcessFactory();

        Assert.IsNotNull(factory);

        var pythonProcess = factory.Build("path", "wow");

        Assert.IsNotNull(pythonProcess);
    }
}