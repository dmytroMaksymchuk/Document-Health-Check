using Microsoft.AspNetCore.Http;
using Moq;
using TorchSharp;
using webapi.Data.DTO;
using webapi.DocumentModule.Implementations.Readability;
using webapi.DocumentParsers;
using webapi.FeatureExtractor;
using webapi.Services;
using static TorchSharp.torch;

namespace webapiTests.DocumentModule.Implementations.Readability;

[TestClass()]
public class ReadabilityModuleTests
{

    private Mock<FeatureExtractorService> _featureExtractor;
    private Mock<CSVreader> _csvReader;
    private Mock<ModelLoader> _modelLoader;
    
    private ReadabilityModule _sut;
    
    [TestInitialize]
    public void Before()
    {
        _csvReader = new Mock<CSVreader>();
        _modelLoader = new Mock<ModelLoader>();
        _featureExtractor = new Mock<FeatureExtractorService>();
    }

    public static IEnumerable<object[]> EvaluateData()
    {
        return new[]
        {
            new object[]
            {
                0.0f, 0.0f, new ModuleResponse("Readability", new decimal(100 - Math.Pow(55.0f, 1.35f)), null, null), // Under 0 score
                0.5f, 1.0f, new ModuleResponse("Readability", new decimal(100 - Math.Pow(55.0, 1.35f)), null, null)
            },
        };
    }

    [DynamicData(nameof(EvaluateData))]
    public void EvaluateTest(float tensorInputValues, float tensorOutputValues, ModuleResponse expected)
    {
       // Setup DocumentParser
       var paragraphs = new string[]
       {
           "The apples are almost ready for picking.",
           "The green green grass is not ready for picking.",
           "Maarten is a grasshopper"
       };
       var documentParserMock = new Mock<DocumentParser>();
       documentParserMock.Setup(x => x.GetParagraphs()).Returns(paragraphs);
       
       // Setup FeatureExtractor
       _featureExtractor.SetReturnsDefault(tensorInputValues);
       
       // Setup model / modelloader
       var model = new Mock<ReadabilityModel>();
       var tensorShape = model.Object.parameters().First(x => true).shape;
       var inputTensor = torch.ones(tensorShape[0]) * tensorInputValues;
       var outputTensor = torch.ones(tensorShape[1]) * tensorOutputValues;
       model.Setup(x => x.forward(inputTensor)).Returns(outputTensor);
       _modelLoader.Setup(x => x.loadModule(It.IsAny<ReadabilityModel>(), It.IsAny<string>())).Returns(model.Object);

       _sut = new ReadabilityModule(_featureExtractor.Object, _csvReader.Object, _modelLoader.Object);
       
       Assert.AreEqual(expected, _sut.Evaluate(documentParserMock.Object));
    }

}