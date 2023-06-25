using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using webapi.Controllers;
using webapi.Data.DTO;
using webapi.Exceptions;
using webapi.Services;

namespace webapiTests.Controllers;

[TestClass]
public class DocumentControllerTests
{

    private Mock<DocumentService> _mockDocumentService = null!;
    private DocumentController _sut = null!;

    [TestInitialize()]
    public void Before()
    {
        _mockDocumentService = new Mock<DocumentService>(null);
        _sut = new DocumentController(_mockDocumentService.Object);
    }

    [TestMethod]
    public void SubmitCorrectDocumentTest()
    {
        FormFile file = new FormFile(Stream.Null, 0, 0, "x", "x");
        file.Headers = new HeaderDictionary();
        file.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

        Dictionary<string, decimal> dict = new()
        {
            { "name", new decimal(0.0001) }
        };

        ModuleResponse res = new ModuleResponse("res1", new decimal(100.0));

        _mockDocumentService.Setup(p => p.ProcessFile(file, dict)).Returns(res);

        ObjectResult response = (ObjectResult)_sut.Submit(dict, file);
        Assert.IsNotNull(response);
        Assert.AreEqual(response.StatusCode, 200);
        Assert.AreEqual(response.Value, res);
    }

    [TestMethod]
    public void SubmitIncorrectDocumentTest()
    {
        FormFile file = new FormFile(Stream.Null, 0, 0, "x", "x");
        file.Headers = new HeaderDictionary();
        file.ContentType = "application/vnd.openxmlformats-officedocument.incorrect.processingml.document";

        Dictionary<string, decimal> dict = new()
        {
            { "name", new decimal(0.0001) }
        };

        _mockDocumentService.Setup(x => x.ProcessFile(file, dict)).Throws(new UnsupportedFileTypeException("Expected: .docx, received: vnd.openxmlformats-officedocument.incorrect.processingml.document"));

        ObjectResult response = (ObjectResult)_sut.Submit(dict, file);
        Assert.IsNotNull(response);
        Assert.AreEqual(response.StatusCode, 400);
        Assert.AreEqual(response.Value, "Expected: .docx, received: vnd.openxmlformats-officedocument.incorrect.processingml.document");
    }

    [TestMethod]
    public void GetAvailableModulesSuccessTest()
    {
        FormFile file = new FormFile(Stream.Null, 0, 0, "x", "wow");
        file.Headers = new HeaderDictionary();
        file.ContentType = "application/vnd.openxmlformats-officedocument.incorrect.processingml.document";

        List<string> result = new() { "module1, module2" };

        _mockDocumentService.Setup(x => x.FindAvailableModules(file)).Returns(result);

        ObjectResult response = (ObjectResult) _sut.GetAvailableModules(file);
        Assert.IsNotNull(response);
        Assert.AreEqual(response.StatusCode, 200);
        Assert.AreEqual(response.Value, result);
    }

    [TestMethod]
    public void GetAvailableModulesFailTest()
    {
        FormFile file = new FormFile(Stream.Null, 0, 0, "x", "wow");
        file.Headers = new HeaderDictionary();
        file.ContentType = "application/vnd.openxmlformats-officedocument.incorrect.processingml.document";

        List<string> result = new() { "module1, module2" };

        _mockDocumentService.Setup(x => x.FindAvailableModules(file)).Throws<DuplicateModuleException>();

        ObjectResult response = (ObjectResult) _sut.GetAvailableModules(file);
        Assert.IsNotNull(response);
        Assert.AreEqual(response.StatusCode,  400);
    }

    [TestMethod]
    public void IsValidFileTest()
    {
        FormFile file = new FormFile(Stream.Null, 0, 0, "x", "wow");
        file.Headers = new HeaderDictionary();
        file.ContentType = "application/vnd.openxmlformats-officedocument.incorrect.processingml.document";

        _mockDocumentService.Setup(x => x.IsValidFile(file)).Returns(true);

        ObjectResult response = (ObjectResult)_sut.IsValidFile(file);
        Assert.IsNotNull(response);
        Assert.AreEqual(response.StatusCode, 200);
    }

    [TestMethod]
    public void IsNotValidFileTest()
    {
        FormFile file = new FormFile(Stream.Null, 0, 0, "x", "wow");
        file.Headers = new HeaderDictionary();
        file.ContentType = "application/vnd.openxmlformats-officedocument.incorrect.processingml.document";

        _mockDocumentService.Setup(x => x.IsValidFile(file)).Throws<ApiException>(() => new UnsupportedFileTypeException("79"));

        ObjectResult response = (ObjectResult)_sut.IsValidFile(file);

        Assert.IsNotNull(response);
        Assert.AreEqual(response.StatusCode, 400);
        Assert.AreEqual(response.Value, "79");
    }

}
