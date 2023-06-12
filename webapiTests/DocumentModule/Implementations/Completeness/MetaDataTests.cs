using com.fasterxml.jackson.annotation;
using Microsoft.AspNetCore.Http;
using Moq;
using webapi.Data.DTO;
using webapi.DocumentModule.Implementations.Completeness;
using webapi.DocumentModule.Implementations.Readability;
using webapi.DocumentParsers;
using static TorchSharp.torch;

namespace webapiTests.DocumentModule.Implementations.Completeness;

[TestClass()]
public class MetaDataTests
{
    // [TestMethod()]
    // public void CompletenessModuleFieldTest()
    // {
    //     CompletenessModule module = new CompletenessModule();
    //         
    //     Assert.IsNotNull(module);
    // }
    //
    // [TestMethod()]
    // public void EvaluateMetaDataEmptyDocumentHistoryTest()
    // {
    //     CompletenessModule module = new CompletenessModule();
    //     Mock<IFormFile> file = new Mock<IFormFile>();
    //     Mock<DocumentParser> parser = new Mock<DocumentParser>(file.Object);
    //     
    //     var metaData = new List<string>() { "Version: 1.0", "Status: Final", "Approver: Name", "Author: Name"};
    //     parser.Setup(x => x.GetTitlePageMetaData()).Returns(metaData);
    //     parser.Setup(x => x.GetDocumentHistoryTable()).Returns(new List<IEnumerable<string>>());
    //     
    //     ModuleResponse res = module.Evaluate(parser.Object);
    //     
    //     Assert.IsNotNull(module);
    //     Assert.AreEqual(new decimal(45), res.SubModules[1].Score);
    //     Assert.AreEqual("Completeness", res.Name);
    //     Assert.AreEqual(2, res.SubModules.Count);
    // }
    //
    // [TestMethod()]
    // public void EvaluateFeedbackMetaData()
    // {
    //     CompletenessModule module = new CompletenessModule();
    //     Mock<IFormFile> file = new Mock<IFormFile>();
    //     Mock<DocumentParser> parser = new Mock<DocumentParser>(file.Object);
    //     
    //     var metaData = new List<string>() { "Status:Final", "Version:", "Approver:", "Author:"};
    //     parser.Setup(x => x.GetTitlePageMetaData()).Returns(metaData);
    //     parser.Setup(x => x.GetDocumentHistoryTable()).Returns(new List<IEnumerable<string>>());
    //     
    //     ModuleResponse res = module.Evaluate(parser.Object);
    //     
    //     Assert.IsNotNull(module);
    //     Assert.AreEqual(new decimal(20), res.SubModules[1].Score);
    //     Assert.AreEqual("Completeness", res.Name);
    //     Assert.AreEqual("<h1>Try the following to improve:</h1><div>Title page data is not in the correct format. &#xA; Should be: Version: x.x, Status: x, Approver: x, Author: x &#xA;Version is not set. &#xA;Approver is not set. &#xA;Author is not set. &#xA;</div>",
    //         res.SubModules[1].Response);
    //     
    //     
    //     metaData = new List<string>() { "Version: 0.5", "Status:Draft", "Approver: Name", "Author: Name"};
    //     parser.Setup(x => x.GetTitlePageMetaData()).Returns(metaData);
    //     res = module.Evaluate(parser.Object);
    //     Assert.AreEqual(new decimal(45), res.SubModules[1].Score);
    //     
    //     metaData = new List<string>() { "Version: notANumber", "Status:", "Approver: Name", "Author: Name"};
    //     parser.Setup(x => x.GetTitlePageMetaData()).Returns(metaData);
    //     res = module.Evaluate(parser.Object);
    //     Assert.AreEqual(new decimal(35), res.SubModules[1].Score);
    //     Assert.AreEqual("<h1>Try the following to improve:</h1><div>Version is not a number. &#xA;Status is not set. &#xA;</div>",
    //         res.SubModules[1].Response);
    // }
    //
    // [TestMethod()]
    // public void CheckDocumentHistoryTest()
    // {
    //     
    // }
}