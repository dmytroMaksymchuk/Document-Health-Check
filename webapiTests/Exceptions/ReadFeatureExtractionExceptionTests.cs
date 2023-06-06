using webapi.Exceptions;

namespace webapiTests.Exceptions;

[TestClass()]
public class ReadFeatureExtractionExceptionTests
{
    [TestMethod()]
    public void EmptyConstructorTest()
    {
        Exception ex = new ReadFeatureExtractionException();

        Assert.IsNotNull(ex);
        Assert.AreEqual(ex.Message, "Exception of type 'webapi.Exceptions.ReadFeatureExtractionException' was thrown.");
        Assert.AreEqual(ex.InnerException, null);
    }

    [TestMethod()]
    public void MessageConstructorTest()
    {
        Exception ex = new ReadFeatureExtractionException("message");

        Assert.IsNotNull(ex);
        Assert.AreEqual(ex.Message, "message");
        Assert.AreEqual(ex.InnerException, null);
    }

    [TestMethod()]
    public void MessageAndInnerExceptionConstructorTest()
    {
        Exception inner = new ReadFeatureExtractionException("inner");
        Exception ex = new ReadFeatureExtractionException("message", inner);

        Assert.IsNotNull(ex);
        Assert.AreEqual(ex.Message, "message");
        Assert.AreEqual(ex.InnerException, inner);
    }
}