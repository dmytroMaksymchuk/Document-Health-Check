using webapi.Attributes;

namespace webapiTests.Attributes;

[TestClass()]
public class DocumentModuleAttributeTests
{
    [TestMethod()]
    public void DocumentModuleAttributeTest()
    {
            DocumentModuleAttribute d = new DocumentModuleAttribute();

            Assert.IsNotNull(d);
            Assert.AreEqual(typeof(DocumentModuleAttribute), d.GetType());
    }
}