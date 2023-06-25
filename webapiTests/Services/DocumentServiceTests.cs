using Microsoft.AspNetCore.Http;
using Moq;
using webapi.Data.DTO;
using webapi.DocumentModule;
using webapi.DocumentParsers;
using webapi.Exceptions;
using webapi.Services;

namespace webapiTests.Services;

[TestClass()]
public class DocumentServiceTests
{

    private DocumentService _sut;
    private Mock<ModuleService> _mockModuleService;
    private List<IModule> _moduleList;
    private HashSet<IModule> _availableModules;

        [TestInitialize()]
    public void Before()
    {
        Mock<IModule> module1Mock = new Mock<IModule>();
        Mock<IModule> module2Mock = new Mock<IModule>();

        module1Mock.Setup(x => x.Name).Returns("m1");
        module2Mock.Setup(x => x.Name).Returns("m2");
        _moduleList = new List<IModule> { module1Mock.Object, module2Mock.Object };
        _availableModules = _moduleList.ToHashSet();

        _mockModuleService = new Mock<ModuleService>(_moduleList);
        _sut = new DocumentService(_mockModuleService.Object);
        _mockModuleService.Setup(x => x.FindAvailableModules(_moduleList)).Returns(_availableModules);
    }

    [TestMethod()]
    public void ProcessEmptyFileTest()
    {
        FormFile file = new FormFile(Stream.Null, 0, 0, "x", "x.docx");
        file.Headers = new HeaderDictionary();
        file.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

        Dictionary<string, decimal> dict = new()
        {
            { "nope", new decimal(002.34) }
        };
        ModuleResponse res = new ModuleResponse("res", new decimal(100.0));

        _mockModuleService.Setup(x => x.EvaluateDocument(null, dict)).Returns(res);

        var ex = Assert.ThrowsException<NotSupportedException>(() =>
        {
            _sut.ProcessFile(file, dict);
        });

        Assert.AreEqual(ex.Message, "No compatible parser found");
        Assert.AreEqual(ex.InnerException.Message, "Parser could not open the file - \"x.docx\", it is most likely corrupted.");
    }

    [TestMethod()]
    public void ProcessIncorrectFileTest()
    {
        FormFile file = new FormFile(Stream.Null, 0, 0, "x", "x");
        file.Headers = new HeaderDictionary();
        file.ContentType = "application/noDocument";

        Dictionary<string, decimal> dict = new()
        {
            { "nope", new decimal(002.34) }
        };

        var ex = Assert.ThrowsException<UnsupportedFileTypeException>(() =>
        {
            _sut.ProcessFile(file, dict);
        });

        Assert.AreEqual(ex.Message, "application/noDocument file type is not supported");
    }

    [TestMethod()]
    public void ProcessCorrectFileTest()
    {
        var stream = File.OpenRead("../../../Services/TestFiles/Test.docx");
        FormFile file = new FormFile(stream, 0, stream.Length, "Test", "Test.docx")
        {
            Headers = new HeaderDictionary(),
            ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
        };

        Dictionary<string, decimal> dict = new()
        {
            { "nope", new decimal(002.34) }
        };
        ModuleResponse res = new ModuleResponse("res", new decimal(100.0));

        _mockModuleService.Setup(x => x.EvaluateDocument(It.IsAny<DocumentParser>(), dict)).Returns(res);

        Assert.AreEqual(_sut.ProcessFile(file, dict), res);
    }

    [TestMethod()]
    public void FIndAvailableModulesAllTest()
    {
        Mock<IFormFile> file = new Mock<IFormFile>();
        Mock<IModule> module = new Mock<IModule>();
        HashSet<IModule> moduleList = new() { module.Object };

        file.Setup(x => x.FileName).Returns("name");
        _mockModuleService.Setup(x => x.AvailableModules).Returns(moduleList);
        module.Setup(x => x.AcceptedDocumentTypes).Returns(new List<string>() {"ALL"});
        module.Setup(x => x.Name).Returns("module");

        List<string> result = _sut.FindAvailableModules(file.Object);
            
        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.Count);
        Assert.AreEqual("module", result[0]);
    }

    [TestMethod()]
    public void FIndAvailableModulesNoneTest()
    {
        Mock<IFormFile> file = new Mock<IFormFile>();
        Mock<IModule> module = new Mock<IModule>();
        HashSet<IModule> moduleList = new() { module.Object };

        file.Setup(x => x.FileName).Returns("name");
        _mockModuleService.Setup(x => x.AvailableModules).Returns(moduleList);
        module.Setup(x => x.AcceptedDocumentTypes).Returns(new List<string>() { "123498726391" });
        module.Setup(x => x.Name).Returns("module");

        List<string> result = _sut.FindAvailableModules(file.Object);

        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count);
    }

    [TestMethod()]
    public void FIndAvailableModulesSpecificTest()
    {
        Mock<IFormFile> file = new Mock<IFormFile>();
        Mock<IModule> module1 = new Mock<IModule>();
        Mock<IModule> module2 = new Mock<IModule>();
        HashSet<IModule> moduleList = new() { module1.Object, module2.Object };

        file.Setup(x => x.FileName).Returns("name");
        _mockModuleService.Setup(x => x.AvailableModules).Returns(moduleList);
        module1.Setup(x => x.AcceptedDocumentTypes).Returns(new List<string>() { "name" });
        module1.Setup(x => x.Name).Returns("module1");
        module2.Setup(x => x.AcceptedDocumentTypes).Returns(new List<string>() { "none" });
        module2.Setup(x => x.Name).Returns("module2");

        List<string> result = _sut.FindAvailableModules(file.Object);

        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.Count);
        Assert.AreEqual("module1", result[0]);
    }


}