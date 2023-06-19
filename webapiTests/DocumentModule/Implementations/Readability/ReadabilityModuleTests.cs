using Moq;
using TorchSharp;
using webapi.Data.DTO;
using webapi.Data.Entities;
using webapi.DocumentModule.Implementations.Readability;
using webapi.DocumentParsers;
using webapi.FeatureExtractor;
using webapi.Services;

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
        _featureExtractor = new Mock<FeatureExtractorService>(null, null);
    }

    [TestMethod]
    public void FieldsTest()
    {
        _sut = new ReadabilityModule(_featureExtractor.Object, _csvReader.Object, _modelLoader.Object);
        
        Assert.IsNotNull(_sut);
        Assert.AreEqual("Readability", _sut.Name);
        CollectionAssert.AreEquivalent(new[] {"ALL"}, _sut.AcceptedDocumentTypes);
        Assert.AreEqual("./Data/PyTorch/Readability.model.bin", _sut.ModelPath);

        _sut.ModelPath = "";

        Assert.AreEqual("", _sut.ModelPath);
    }

    public static IEnumerable<object[]> EvaluateData()
    {
        return new[]
        {
            new object[]
            {
                0.0f,
                0.0f,
                new ModuleResponse("Readability", new decimal(100 - Math.Pow(55.0f, 1.35f)), new List<ModuleResponse>(), """
                <div class="entry">                  <h2>Readability feedback</h2>                  <h3>Problematic paragraphs: </h3>                  <div class="body">                    <ul class="par_list">                    </ul>                  </div>                </div>
                """), // Under 0 score
            },
            new object[]
            {
                0.5f,
                1.0f,
                new ModuleResponse("Readability", new decimal(100 - Math.Pow(55.0, 1.35f)), new List<ModuleResponse>(), """
                <div class="entry">                  <h2>Readability feedback</h2>                  <h3>Problematic paragraphs: </h3>                  <div class="body">                    <ul class="par_list">                    </ul>                  </div>                </div>
                """),
            }
        };
    }

    [TestMethod]
    [DynamicData(nameof(EvaluateData), DynamicDataSourceType.Method)]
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
       _featureExtractor.Setup(x => x.FleschKincaid(It.IsAny<string>())).Returns(tensorInputValues);
       _featureExtractor.Setup(x => x.GunningFog(It.IsAny<string>())).Returns(tensorInputValues);
       _featureExtractor.Setup(x => x.ModifierVariety(It.IsAny<string>())).Returns(tensorInputValues);
       _featureExtractor.Setup(x => x.NonModalVerbsRatio(It.IsAny<string>())).Returns(tensorInputValues);
       _featureExtractor.Setup(x => x.AgeOfAcquisition(It.IsAny<string>())).Returns(tensorInputValues);
       _featureExtractor.Setup(x => x.Familiarity(It.IsAny<string>())).Returns(tensorInputValues);

       // Setup model / modelloader
       var model = new Mock<ReadabilityModel>();
       var tensorShape = new long[]{6, 10};
       var inputTensor = torch.ones(tensorShape[0]) * tensorInputValues;
       var outputTensor = torch.ones(tensorShape[1]) * tensorOutputValues;
       model.Setup(x => x.forward(inputTensor)).Returns(outputTensor);
       _modelLoader.Setup(x => x.LoadModule(It.IsAny<ReadabilityModel>(), It.IsAny<string>())).Returns(model.Object);

       _sut = new ReadabilityModule(_featureExtractor.Object, _csvReader.Object, _modelLoader.Object);

       var response = _sut.Evaluate(documentParserMock.Object);
       Assert.AreEqual(expected.Name, response.Name);
       Console.WriteLine(response.Response);
       Assert.AreEqual(expected.Response, response.Response);
    }

    [TestMethod]
    public void TrainTest()
    {
        var model = new Mock<ReadabilityModel>();
        
        // Setup Model loader
        _modelLoader.Setup(x => x.LoadModule(It.IsAny<ReadabilityModel>(), It.IsAny<string>())).Returns(model.Object);
        // Setup FeatureExtractor
        _featureExtractor.SetReturnsDefault(0.01f);
        // Setup CSVreader
        IEnumerable<ReadabilityStatistics> csvContents = new[]
        {
            new ReadabilityStatistics() {Excerpt = "This is a mocked except", LexileBand = "1200"}
        };
        _csvReader.Setup(x => x.ReadCSV<ReadabilityStatistics>(It.IsAny<string>())).Returns(csvContents);

        
        _sut = new ReadabilityModule(_featureExtractor.Object, _csvReader.Object, _modelLoader.Object);
    }

}
