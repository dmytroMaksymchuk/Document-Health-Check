using webapi.Attributes;

namespace webapiTests.Attributes;

[TestClass()]
public class DocumentParserAttributeTests
{
    [TestMethod()]
    public void DocumentParserAttributeTest()
    {
        FileParserAttribute d = new FileParserAttribute("79");

        Assert.IsNotNull(d);
        Assert.AreEqual(d.FileContentType, "79");
    }
}