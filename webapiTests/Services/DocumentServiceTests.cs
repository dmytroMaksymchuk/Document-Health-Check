using Microsoft.AspNetCore.Http;
using webapi.Exceptions;

namespace webapi.Services.Tests
{
    [TestClass()]
    public class DocumentServiceTests
    {
        [TestMethod()]
        public void ProcessCorrectFileTest()
        {
            DocumentService dService = new DocumentService();
            FormFile file = new FormFile(Stream.Null, 0, 0, "x", "x");
            file.Headers = new HeaderDictionary();
            file.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

            Assert.AreEqual(dService.ProcessFile(file), 1);
        }

        [TestMethod()]
        public void ProcessIncorrectFileTest()
        {
            DocumentService dService = new DocumentService();
            FormFile file = new FormFile(Stream.Null, 0, 0, "x", "x");
            file.Headers = new HeaderDictionary();
            file.ContentType = "application/noDocument";

            var ex = Assert.ThrowsException<InvalidFileTypeException>(() =>
            {
                dService.ProcessFile(file);
            });

            Assert.AreEqual(ex.Message, "Expected: .docx, received: noDocument");
        }
    }
}