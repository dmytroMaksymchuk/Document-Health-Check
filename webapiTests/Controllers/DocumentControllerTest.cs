using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using webapi.Controllers;
using webapi.Exceptions;
using webapi.Services;

namespace webapiTests.Controllers
{
    [TestClass]
    public class DocumentControllerTest
    {

        private Mock<DocumentService> _mockDocumentService = null!;
        private DocumentController _sut = null!;

        [TestInitialize()]
        public void Before()
        {
            _mockDocumentService = new Mock<DocumentService>();
            _sut = new DocumentController(_mockDocumentService.Object);
        }

        [TestMethod]
        public void SubmitCorrectDocumentTest()
        {
            FormFile file = new FormFile(Stream.Null, 0, 0, "x", "x");
            file.Headers = new HeaderDictionary();
            file.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

            _mockDocumentService.Setup(p => p.ProcessFile(file)).Returns(1);

            ObjectResult response = (ObjectResult)_sut.Submit(file);
            Assert.IsNotNull(response);
            Assert.AreEqual(response.StatusCode, 200);
            Assert.AreEqual(response.Value, 1);
        }

        [TestMethod]
        public void SubmitIncorrectDocumentTest()
        {
            FormFile file = new FormFile(Stream.Null, 0, 0, "x", "x");
            file.Headers = new HeaderDictionary();
            file.ContentType = "application/vnd.openxmlformats-officedocument.incorrect.processingml.document";

            _mockDocumentService.Setup(x => x.ProcessFile(file)).Throws(new InvalidFileTypeException("Expected: .docx, received: vnd.openxmlformats-officedocument.incorrect.processingml.document"));

            ObjectResult response = (ObjectResult)_sut.Submit(file);
            Assert.IsNotNull(response);
            Assert.AreEqual(response.StatusCode, 400);
            Assert.AreEqual(response.Value, "Expected: .docx, received: vnd.openxmlformats-officedocument.incorrect.processingml.document");
        }

        [TestMethod]
        public void GetModulesTest()
        {
            ObjectResult response = (ObjectResult)_sut.GetModules();
            Assert.IsNotNull(response);
            Assert.AreEqual(response.StatusCode, 501);
        }


    }
}
