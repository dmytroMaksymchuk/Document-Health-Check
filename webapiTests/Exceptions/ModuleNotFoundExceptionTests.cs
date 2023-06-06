using webapi.Exceptions;

namespace webapiTests.Exceptions;

[TestClass()]
public class ModuleNotFoundExceptionTests
{
    [TestMethod()]
    public void EmptyConstructorTest()
    {
        Exception ex = new ModuleNotFoundException();

        Assert.IsNotNull(ex);
        Assert.AreEqual(ex.Message, "Exception of type 'webapi.Exceptions.ModuleNotFoundException' was thrown.");
        Assert.AreEqual(ex.InnerException, null);
    }

    [TestMethod()]
    public void MessageConstructorTest()
    {
        Exception ex = new ModuleNotFoundException("message");

        Assert.IsNotNull(ex);
        Assert.AreEqual(ex.Message, "message");
        Assert.AreEqual(ex.InnerException, null);
    }

    [TestMethod()]
    public void MessageAndInnerExceptionConstructorTest()
    {
        Exception inner = new ModuleNotFoundException("inner");
        Exception ex = new ModuleNotFoundException("message", inner);

        Assert.IsNotNull(ex);
        Assert.AreEqual(ex.Message, "message");
        Assert.AreEqual(ex.InnerException, inner);
    }
}