using webapi.Attributes;

namespace webapiTests.Attributes;

[TestClass()]
public class DocumentParserAttributeTests
{
    [TestMethod()]
    public void DocumentParserAttributeTest()
    {
        DocumentParserAttribute d = new DocumentParserAttribute("79");

        Assert.IsNotNull(d);
        Assert.AreEqual(d.FileContentType, "79");
    }
}