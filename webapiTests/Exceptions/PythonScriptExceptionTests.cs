using webapi.Exceptions;

namespace webapiTests.Exceptions;

[TestClass()]
public class PythonScriptExceptionTests
{
    [TestMethod()]
    public void EmptyConstructorTest()
    {
        Exception ex = new PythonScriptException();

        Assert.IsNotNull(ex);
        Assert.AreEqual(ex.Message, "Exception of type 'webapi.Exceptions.PythonScriptException' was thrown.");
        Assert.AreEqual(ex.InnerException, null);
    }

    [TestMethod()]
    public void MessageConstructorTest()
    {
        Exception ex = new PythonScriptException("message");

        Assert.IsNotNull(ex);
        Assert.AreEqual(ex.Message, "message");
        Assert.AreEqual(ex.InnerException, null);
    }

    [TestMethod()]
    public void MessageAndInnerExceptionConstructorTest()
    {
        Exception inner = new PythonScriptException("inner");
        Exception ex = new PythonScriptException("message", inner);

        Assert.IsNotNull(ex);
        Assert.AreEqual(ex.Message, "message");
        Assert.AreEqual(ex.InnerException, inner);
    }
}