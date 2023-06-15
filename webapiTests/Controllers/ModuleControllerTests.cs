using Microsoft.AspNetCore.Mvc;
using Moq;
using webapi.Controllers;
using webapi.DocumentModule;
using webapi.Exceptions;
using webapi.Services;

namespace webapiTests.Controllers;

[TestClass()]
public class ModuleControllerTests
{

    private Mock<ModuleService> _mockModuleService;
    private ModuleController _sut;

    [TestInitialize()]
    public void Before()
    {
        _mockModuleService = new Mock<ModuleService>(new List<IModule>());
        _sut = new ModuleController(_mockModuleService.Object);
    }


    [TestMethod()]
    public void GetModulesSuccessTest()
    {
        Mock<IModule> module = new Mock<IModule>();

        HashSet<IModule> list = new()
            { module.Object };

        _mockModuleService.Setup(x => x.AvailableModules).Returns(list);

        ObjectResult response = (ObjectResult)_sut.GetAllModules();

        Assert.IsNotNull(response);
        Assert.AreEqual(response.StatusCode, 200);
        Assert.AreEqual(response.Value, list);

        HashSet<IModule> set = (HashSet<IModule>) response.Value;
        Assert.IsNotNull(set);
        Assert.AreEqual(set.Count, 1);
    }

    [TestMethod()]
    public void GetModulesFailTest()
    {
        _mockModuleService.Setup(x => x.AvailableModules).Throws<DuplicateModuleException>();

        ObjectResult response = (ObjectResult)_sut.GetAllModules();

        Assert.IsNotNull(response);
        Assert.AreEqual(response.StatusCode, 400);
    }
}