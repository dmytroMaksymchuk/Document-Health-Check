using System.Reflection;
using Microsoft.AspNetCore.Http;
using Moq;
using webapi.Data;
using webapi.DocumentModule;
using webapi.Exceptions;
using webapi.FeatureExtractors;

namespace webapi.Services.Tests
{
    [TestClass()]
    public class DocumentServiceTests
    {

        private DocumentService _sut;
        private Mock<ModuleService> _mockModuleService;

        [TestInitialize()]
        public void Before()
        {
            _mockModuleService = new Mock<ModuleService>();
            _sut = new DocumentService(_mockModuleService.Object);
        }

        [TestMethod()]
        public void ProcessEmptyFileTest()
        {
            FormFile file = new FormFile(Stream.Null, 0, 0, "x", "x.docx");
            file.Headers = new HeaderDictionary();
            file.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

            Dictionary<String, decimal> dict = new()
            {
                { "nope", new decimal(002.34) }
            };
            ModuleResponse res = new ModuleResponse("res", new decimal(100.0));

            _mockModuleService.Setup(x => x.EvaluateDocument(null, dict)).Returns(res);

            var ex = Assert.ThrowsException<TargetInvocationException>(() =>
            {
                _sut.ProcessFile(file, dict);
            });

            Assert.AreEqual(ex.Message, "Exception has been thrown by the target of an invocation.");
        }

        [TestMethod()]
        public void ProcessIncorrectFileTest()
        {
            FormFile file = new FormFile(Stream.Null, 0, 0, "x", "x");
            file.Headers = new HeaderDictionary();
            file.ContentType = "application/noDocument";

            Dictionary<String, decimal> dict = new()
            {
                { "nope", new decimal(002.34) }
            };

            var ex = Assert.ThrowsException<InvalidFileTypeException>(() =>
            {
                _sut.ProcessFile(file, dict);
            });

            Assert.AreEqual(ex.Message, "Expected: .docx, received: noDocument");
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

            Dictionary<String, decimal> dict = new()
            {
                { "nope", new decimal(002.34) }
            };
            ModuleResponse res = new ModuleResponse("res", new decimal(100.0));

            _mockModuleService.Setup(x => x.EvaluateDocument(It.IsAny<DocumentParser>(), dict)).Returns(res);

            Assert.AreEqual(_sut.ProcessFile(file, dict), res);
        }


    }
}