using Moq;
using webapi.DocumentModule;
using webapi.DocumentModule.Implementations.TorchSharp;
using webapi.Services;

namespace webapiTests.Services;

[TestClass()]
public class ModuleServiceTests
{
    private ModuleService _sut;
    private Mock<IModule> _module1Mock;
    private Mock<IModule> _module2Mock;

    [TestInitialize()]
    public void Before()
    {
        _module1Mock = new Mock<IModule>();
        _module2Mock = new Mock<IModule>();

        _sut = new ModuleService
        {
            AvailableModules = new HashSet<IModule>
            {
                _module1Mock.Object,
                _module2Mock.Object
            }
        };
    }

    [TestMethod()]
    public void SelectAllModulesTest()
    {
        Dictionary<String, decimal> dict = new()
        {
            { "m1", new decimal(60.0) },
            { "m2", new decimal(40.0) }
        };

        _module1Mock.Setup(x => x.Name).Returns("m1");
        _module2Mock.Setup(x => x.Name).Returns("m2");

        List<(IModule, decimal)> expected = new()
        {
            (_module1Mock.Object, new decimal(60.0)),
            (_module2Mock.Object, new decimal(40.0))
        };

        List<(IModule, decimal)> actual = _sut.SelectModules(dict);

        Assert.AreEqual(actual.ToString(), expected.ToString());
        Assert.AreEqual(actual[0].Item2, expected[0].Item2);
        Assert.AreEqual(actual[1].Item2, expected[1].Item2);
        Assert.IsTrue(actual.Count == 2);
        Assert.AreNotEqual(actual[1].Item2, expected[0].Item2);
    }

    [TestMethod()]
    public void SelectSomeModulesTest()
    {
        Dictionary<String, decimal> dict = new()
        {
            { "m1", new decimal(100.0) }
        };

        _module1Mock.Setup(x => x.Name).Returns("m1");
        _module2Mock.Setup(x => x.Name).Returns("m2");

        List<(IModule, decimal)> expected = new()
        {
            (_module1Mock.Object, new decimal(100.0)),
        };

        List<(IModule, decimal)> actual = _sut.SelectModules(dict);

        Assert.AreEqual(actual.ToString(), expected.ToString());
        Assert.AreEqual(actual[0].Item2, expected[0].Item2);
        Assert.IsTrue(actual.Count == 1);
    }


    [TestMethod()]
    public void EvaluateDocumentTest()
    {
        Assert.Fail();
    }

    [TestMethod()]
    public void TrainTest()
    {
        Assert.Fail();
    }
}