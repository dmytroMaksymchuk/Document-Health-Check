namespace webapi.Exceptions.Tests;

[TestClass()]
public class PythonScriptExceptionTests
{
    [TestMethod()]
    public void EmptyConstructorTest()
    {
        Exception ex = new PythonScriptException();

        Assert.IsNotNull(ex);
        Assert.AreEqual(ex.Message, "Exception of type 'webapi.Exceptions.DuplicateModuleException' was thrown.");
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