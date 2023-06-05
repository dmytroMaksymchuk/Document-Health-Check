using webapi.Exceptions;

namespace webapiTests.Exceptions;

[TestClass()]
public class EmptyModuleWeightsExceptionTests
{
    [TestMethod()]
    public void EmptyConstructorTest()
    {
        Exception ex = new EmptyModuleWeightsException();

        Assert.IsNotNull(ex);
        Assert.AreEqual(ex.Message, "Exception of type 'webapi.Exceptions.EmptyModuleWeightsException' was thrown.");
        Assert.AreEqual(ex.InnerException, null);
    }

    [TestMethod()]
    public void MessageConstructorTest()
    {
        Exception ex = new EmptyModuleWeightsException("message");

        Assert.IsNotNull(ex);
        Assert.AreEqual(ex.Message, "message");
        Assert.AreEqual(ex.InnerException, null);
    }

    [TestMethod()]
    public void MessageAndInnerExceptionConstructorTest()
    {
        Exception inner = new EmptyModuleWeightsException("inner");
        Exception ex = new EmptyModuleWeightsException("message", inner);

        Assert.IsNotNull(ex);
        Assert.AreEqual(ex.Message, "message");
        Assert.AreEqual(ex.InnerException, inner);
    }
}