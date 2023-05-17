using Microsoft.AspNetCore.Mvc;
using Moq;
using webapi.Controllers;
using webapi.DocumentModule;
using webapi.DocumentModule.Implementations.TorchSharp;
using webapi.Services;

namespace webapiTests.Controllers
{
    [TestClass()]
    public class ModuleControllerTests
    {

        private Mock<ModuleService> _mockModuleService;
        private ModuleController _sut;

        [TestInitialize()]
        public void Before()
        {
            _mockModuleService = new Mock<ModuleService>();
            _sut = new ModuleController(_mockModuleService.Object);
        }


        [TestMethod()]
        public void GetModulesTest()
        {
            HashSet<IModule> list = new ()
                { new DummyTorchSharpModule() };

            _mockModuleService.Setup(x => x.AvailableModules).Returns(list);

            ObjectResult response = (ObjectResult) _sut.GetModules();

            Assert.IsNotNull(response);
            Assert.AreEqual(response.StatusCode, 200);
            Assert.AreEqual(response.Value, list);

            HashSet<IModule> set = (HashSet<IModule>) response.Value;
            Assert.IsNotNull(set);
            Assert.AreEqual(set.Count, 1);
        }
    }
}