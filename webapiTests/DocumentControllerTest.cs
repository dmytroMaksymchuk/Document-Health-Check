using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using webapi.Controllers;
using webapi.Services;

namespace webapiTests
{
    [TestClass]
    internal class DocumentControllerTest
    {
        
        private Mock<DocumentService>? _mockDocumentService;
        private DocumentController sut;

        [ClassInitialize]
        public void before()
        {
            _mockDocumentService = new Mock<DocumentService>();
            sut = new DocumentController(_mockDocumentService.Object);
        }
        
        [TestMethod]
        public void SubitDocumentTest()
        {
            FormFile file = new FormFile(null, 0, 0, null, null);
            file.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

            _mockDocumentService.Setup(x => x.ProcessFile(file)).Returns(1);

            ObjectResult response = (ObjectResult)sut.Submit(file);
            Assert.IsNotNull(response);
            Assert.AreEqual(response.Value, "1");
        }


    }
}
