using Microsoft.AspNetCore.Http;
using Moq;
using webapi.Data.DTO;
using webapi.DocumentModule.Implementations.Readability;
using webapi.DocumentParsers;
using static TorchSharp.torch;

namespace webapiTests.DocumentModule.Implementations.Readability;

[TestClass()]
public class ReadabilityModuleTests
{
    [TestMethod()]
    public void ReadabilityModuleFieldTest()
    {
        ReadabilityModule module = new ReadabilityModule();
            
        Assert.IsNotNull(module);
        Assert.AreEqual(module.ModelPath, "./Data/PyTorch/Readability.model.bin");
        Assert.AreEqual(module.Name, "Readability");

        module.ModelPath = "";

        Assert.AreEqual("", module.ModelPath);
    }

    [TestMethod()]
    public void EvaluateTest()
    {
        Mock<ReadabilityModule> module = new Mock<ReadabilityModule>() { CallBase = true };
        Mock<ReadabilityModel> model = new Mock<ReadabilityModel>();
        Mock<IFormFile> file = new Mock<IFormFile>();
        Mock<AbstractDocumentParser> parser = new Mock<AbstractDocumentParser>(file.Object, "");
        module.Object.Model = model.Object;

        Tensor t = tensor(new[] { 0.00001f, 0.00001f , 0.0002f, 000000.2f, 0.15865431f, 0.13213f});
        module.Setup(x => x.TextToTensor("This is a test")).Returns(t);
        module.Setup(x => x.GetModel()).Returns(model.Object);
        
        parser.Setup(x => x.GetParagraphs()).Returns(new List<string>(1) { "This is a test" });
        model.Setup(x => x.forward(t)).Returns(t);

        ModuleResponse result = module.Object.Evaluate(parser.Object);
            
        Assert.IsNotNull(result);
        Assert.IsNotNull(result.SubModules);
        Assert.AreEqual(1, result.SubModules.Count);
        Assert.AreEqual("Readability", result.Name);
        Assert.AreEqual(new decimal(22.8707671599988d), result.Score);

        ModuleResponse subModule = result.SubModules[0];
        Assert.AreEqual("Difficulty class 0~9", subModule.Name);
        Assert.AreEqual(new decimal(4), subModule.Score);

    }

    [TestMethod()]
    public void EvaluateUnderZeroTest()
    {
        Mock<ReadabilityModule> module = new Mock<ReadabilityModule>() { CallBase = true };
        Mock<ReadabilityModel> model = new Mock<ReadabilityModel>();
        Mock<IFormFile> file = new Mock<IFormFile>();
        Mock<AbstractDocumentParser> parser = new Mock<AbstractDocumentParser>(file.Object, "");
        module.Object.Model = model.Object;

        Tensor t = tensor(new[] { 0.1f, 0.33f, 0.44f });
        module.Setup(x => x.TextToTensor("This is a test")).Returns(t);
        module.Setup(x => x.GetModel()).Returns(model.Object);
        parser.Setup(x => x.GetParagraphs()).Returns(new List<string>(1) { "This is a test" });
        model.Setup(x => x.forward(t)).Returns(t);

        ModuleResponse result = module.Object.Evaluate(parser.Object);

        Assert.IsNotNull(result);
        Assert.AreEqual(new decimal(0), result.Score);

        ModuleResponse subModule = result.SubModules[0];
        Assert.AreEqual("Difficulty class 0~9", subModule.Name);
        Assert.AreEqual(new decimal(3), subModule.Score);
    }

    [TestMethod()]
    public void GetModelTest()
    {
        ReadabilityModule module = new ReadabilityModule();
        var model = module.GetModel();

        Assert.IsNotNull(model);

        module.Model = null;

        Assert.IsNull(module.Model);
    }
}