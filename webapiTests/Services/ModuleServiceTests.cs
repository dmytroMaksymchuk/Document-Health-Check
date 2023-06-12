using Moq;
using webapi.Data.DTO;
using webapi.DocumentModule;
using webapi.DocumentParsers;
using webapi.Exceptions;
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

        _module1Mock.Setup(x => x.Name).Returns("m1");
        _module2Mock.Setup(x => x.Name).Returns("m2");

        _sut = new ModuleService(new List<IModule>() {_module1Mock.Object, _module2Mock.Object});

        HashSet<IModule> set = new HashSet<IModule>
        {
            _module1Mock.Object,
            _module2Mock.Object
        };
    }

    [TestMethod()]
    public void SelectAllModulesTest()
    {
        Dictionary<string, decimal> dict = new()
        {
            { "m1", new decimal(60.0) },
            { "m2", new decimal(40.0) }
        };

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
        Dictionary<string, decimal> dict = new()
        {
            { "m1", new decimal(100.0) }
        };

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
    public void SelectNotExistingModuleTest()
    {
        Dictionary<string, decimal> dict = new()
        {
            { "notFound", new decimal(100.0) }
        };

        var ex = Assert.ThrowsException<ModuleNotFoundException>(() =>
        {
            _sut.SelectModules(dict);
        });
        Assert.AreEqual(ex.Message, "Module with name: 'notFound' was not found");
    }

    [TestMethod()]
    public void SelectMultipleNotExistingModulesTest()
    {
        Dictionary<string, decimal> dict = new()
        {
            { "notFound1", new decimal(50.0) },
            { "notFound2", new decimal(50.0) }
        };

        var ex = Assert.ThrowsException<ModuleNotFoundException>(() =>
        {
            _sut.SelectModules(dict);
        });
        Assert.AreEqual(ex.Message, "Modules with names: [notFound1, notFound2] were not found");
    }

    [TestMethod()]
    public void SelectExistingAndNotExistingModuleTest()
    {
        Dictionary<string, decimal> dict = new()
        {
            { "m1", new decimal(50.0) },
            { "notFound", new decimal(50.0) }
        };

        var ex = Assert.ThrowsException<ModuleNotFoundException>(() =>
        {
            _sut.SelectModules(dict);
        });
        Assert.AreEqual(ex.Message, "Module with name: 'notFound' was not found");
    }

    [TestMethod()]
    public void EmptyModuleWeights()
    {
        Dictionary<string, decimal> dict = new Dictionary<string, decimal>();
        var ex = Assert.ThrowsException<EmptyModuleWeightsException>(() =>
        {
            _sut.SelectModules(dict);
        });
        Assert.AreEqual(ex.Message, "No modules to evaluate were given");
    }

    [TestMethod()]
    public void WeightTotalMoreThan100Test()
    {
        Dictionary<string, decimal> dict = new()
        {
            { "m2", new decimal(34.0) },
            { "m1", new decimal(70.0) }
        };

        var ex = Assert.ThrowsException<IncorrectWeightTotalException>(() =>
        {
            _sut.SelectModules(dict);
        });
        Assert.AreEqual(ex.Message, "Weights of all modules do not add up to 100, total was: 104");
    }

    [TestMethod()]
    public void WeightTotalLessThan100Test()
    {
        Dictionary<string, decimal> dict = new()
        {
            { "m2", new decimal(9.0) },
            { "m1", new decimal(70.0) }
        };

        var ex = Assert.ThrowsException<IncorrectWeightTotalException>(() =>
        {
            _sut.SelectModules(dict);
        });
        Assert.AreEqual(ex.Message, "Weights of all modules do not add up to 100, total was: 79");
    }

    [TestMethod()]
    public void InvalidSubZeroWeightTest()
    {
        Dictionary<string, decimal> dict = new()
        {
            { "m2", new decimal(-9.0) },
            { "m1", new decimal(70.0) }
        };

        var ex = Assert.ThrowsException<IllegalWeightException>(() =>
        {
            _sut.SelectModules(dict);
        });
        Assert.AreEqual(ex.Message, "Given weight is not allowed: -9");
    }

    [TestMethod()]
    public void InvalidAbove100WeightTest()
    {
        Dictionary<string, decimal> dict = new()
        {
            { "m2", new decimal(120.0) },
            { "m1", new decimal(70.0) }
        };

        var ex = Assert.ThrowsException<IllegalWeightException>(() =>
        {
            _sut.SelectModules(dict);
        });
        Assert.AreEqual(ex.Message, "Given weight is not allowed: 120");
    }

    [TestMethod()]
    public void EvaluateDocumentWithAllModulesTest()
    {

        Mock<DocumentParser> parser = new Mock<DocumentParser>(null, "");

        Dictionary<string, decimal> dict = new()
        {
            { "m1", new decimal(80.0) },
            { "m2", new decimal(20.0) }
        };

        ModuleResponse res = new ModuleResponse("res", new decimal(50));
        _module1Mock.Setup(x => x.Evaluate(parser.Object)).Returns(res);
        _module2Mock.Setup(x => x.Evaluate(parser.Object)).Returns(res);

        res = _sut.EvaluateDocument(parser.Object, dict);

        Assert.IsNotNull(res);
        Assert.IsInstanceOfType(res, typeof(ModuleResponse));
        Assert.AreEqual(res.Name, "Total");
        Assert.AreEqual(res.Score, new decimal(50));

        _module1Mock.Verify(x => x.Evaluate(parser.Object), Times.Once);
        _module2Mock.Verify(x => x.Evaluate(parser.Object), Times.Once);
    }

    [TestMethod()]
    public void EvaluateDocumentModuleAbove100ScoreTest()
    {

        Mock<DocumentParser> parser = new Mock<DocumentParser>(null, "");

        Dictionary<string, decimal> dict = new()
        {
            { "m1", new decimal(80.0) },
            { "m2", new decimal(20.0) }
        };

        ModuleResponse res = new ModuleResponse("res", new decimal(101));
        _module1Mock.Setup(x => x.Evaluate(parser.Object)).Returns(res);
        _module2Mock.Setup(x => x.Evaluate(parser.Object)).Returns(res);

        res = _sut.EvaluateDocument(parser.Object, dict);

        Assert.IsNotNull(res);
        Assert.IsInstanceOfType(res, typeof(ModuleResponse));
        Assert.AreEqual(res.Name, "Total");
        Assert.AreEqual(res.Score, new decimal(100));

        _module1Mock.Verify(x => x.Evaluate(parser.Object), Times.Once);
        _module2Mock.Verify(x => x.Evaluate(parser.Object), Times.Once);
    }

    [TestMethod()]
    public void EvaluateDocumentModuleUnder0ScoreTest()
    {

        Mock<DocumentParser> parser = new Mock<DocumentParser>(null, "");

        Dictionary<string, decimal> dict = new()
        {
            { "m1", new decimal(80.0) },
            { "m2", new decimal(20.0) }
        };

        ModuleResponse res = new ModuleResponse("res", new decimal(-1));
        _module1Mock.Setup(x => x.Evaluate(parser.Object)).Returns(res);
        _module2Mock.Setup(x => x.Evaluate(parser.Object)).Returns(res);

        res = _sut.EvaluateDocument(parser.Object, dict);

        Assert.IsNotNull(res);
        Assert.IsInstanceOfType(res, typeof(ModuleResponse));
        Assert.AreEqual(res.Name, "Total");
        Assert.AreEqual(res.Score, new decimal(0));

        _module1Mock.Verify(x => x.Evaluate(parser.Object), Times.Once);
        _module2Mock.Verify(x => x.Evaluate(parser.Object), Times.Once);
    }

    [TestMethod]
    public void FindAvailableModulesTest()
    {
        List<IModule> modules = new List<IModule>() { _module1Mock.Object, _module2Mock.Object };
        HashSet<IModule> res = _sut.FindAvailableModules(modules);

        Assert.IsNotNull(res);
        Assert.IsTrue(res.Contains(_module1Mock.Object));
    }

    [TestMethod]
    public void FindAvailableModulesDuplicateNameTest()
    {
        _module2Mock.Setup(x => x.Name).Returns("m1");
        List<IModule> modules = new List<IModule>() { _module1Mock.Object, _module2Mock.Object };

        var ex = Assert.ThrowsException<DuplicateModuleException>(() =>
        {
            _sut.FindAvailableModules(modules);
        });

        Assert.IsNotNull(ex);
        Assert.AreEqual(ex.Message, "Found multiple modules with the same name");
    }

    [TestMethod()]
    public void TrainAllTest()
    {
        List<string> input = new()
        {
            "m1",
            "m2"
        };

        _sut.Train(input);

        _module1Mock.Verify(x => x.Train(), Times.Once);
        _module2Mock.Verify(x => x.Train(), Times.Once);
    }

    [TestMethod()]
    public void TrainSomeTest()
    {
        List<string> input = new()
        {
            "m1"
        };

        _sut.Train(input);

        _module1Mock.Verify(x => x.Train(), Times.Once);
        _module2Mock.Verify(x => x.Train(), Times.Never);
    }
}