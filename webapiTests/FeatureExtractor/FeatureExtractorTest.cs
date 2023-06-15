using java.io;
using Moq;
using opennlp.tools.postag;
using opennlp.tools.tokenize;
using webapi.Data.Entities;
using webapi.FeatureExtractor;
using webapi.Services;

namespace webapiTests.FeatureExtractor;

[TestClass]
public class FeatureExtractorTest
{
    private Mock<NLPService> _nlpServiceMock;
    private Mock<CSVreader> _csvReader;
    private FeatureExtractorService _sut;
    [TestInitialize]
    public void Before()
    {
        _nlpServiceMock = new Mock<NLPService>();
        _csvReader = new Mock<CSVreader>();
    }
    
    [TestMethod]
    [DataRow("camel", 2)]
    [DataRow("caramel", 3)]
    [DataRow("heuristic", 3)]
    [DataRow("tell", 1)]
    [DataRow("map", 1)]
    [DataRow("misapprehension", 5)]
    public void SyllableNumberTest(string word, int numSyl)
    {
        // Precondition
        _sut = new FeatureExtractorService(null, null);
            
        Assert.AreEqual(numSyl, _sut.GetNumberOfSyllablesEnglish(word));
    }

    [TestMethod]
    [DataRow("Why does everyone     get different.", 49.5d)]
    [DataRow("m awkdlawd mdkldamw rkmgklmg eklesfeslf", 66.4d)]
    public void FleschKincaidTest(string word, double score)
    {
        // Precondition: Setup mock
        _nlpServiceMock.Setup(x => x.Tokenize(It.IsAny<string>())).Returns(WhitespaceTokenizer.INSTANCE.tokenize((word)));
        _sut = new FeatureExtractorService(_nlpServiceMock.Object, null);

        Assert.IsTrue(score - (0.1f * score) < _sut.FleschKincaid(word));
        Assert.IsTrue(score + (0.1f * score) > _sut.FleschKincaid(word));
    }

    [TestMethod]
    [DataRow("The quick brown fox", 0.0f, new string[] {"DT", "JJ", "JJ", "NN"})]
    [DataRow("Foxy the fox is foxing along happily ever\n foxing", (3  / 9.0f), new string[] {"NNP", "DT", "NN", "VBZ", "VBG", "IN", "RB", "RB", "VBG"})]
    [DataRow("The computer is happy", (1.0f / 4.0f), new string[] {"DT", "NN", "VBZ", "JJ"})]
    public void VerTest(string text, float res, string[] tags)
    {
        // Mock Tagger
        _nlpServiceMock.Setup(x => x.Tokenize(It.IsAny<string>())).Returns(WhitespaceTokenizer.INSTANCE.tokenize(text));
        _nlpServiceMock.Setup(x => x.Tag(WhitespaceTokenizer.INSTANCE.tokenize(text))).Returns(tags);
        _sut = new FeatureExtractorService(_nlpServiceMock.Object, null);

        Assert.AreEqual(res, _sut.NonModalVerbsRatio(text));
    }
    
    [TestMethod]
    [DataRow("I am testing happily", 11.60f)]
    [DataRow("Everyone loves writing unit tests, they are simply amazing", 8.49f)]
    [DataRow("This sentence makes no sense: akdklmawldkagknaowdnaw sdfsefseflsef", 14.23f)]
    public void GunningFogTest(string text, float ex)
    {
        _nlpServiceMock.Setup(x => x.Tokenize(It.IsAny<string>())).Returns(WhitespaceTokenizer.INSTANCE.tokenize(text));
        _sut = new FeatureExtractorService(_nlpServiceMock.Object, null);
        
        var res = _sut.GunningFog(text);
        
        Assert.IsTrue(ex > (0.1f * res) - res);
        Assert.IsTrue(ex < (0.1f * res) + res);
    }

    [TestMethod]
    [DataRow("The quick brown fox", (1.0f / 2.0f), new string[] {"DT", "JJ", "JJ", "NN"})]
    [DataRow("Foxy the fox is foxing along happily ever foxing", (2.0f  / 9.0f), new string[] {"NNP", "DT", "NN", "VBZ", "VBG", "IN", "RB", "RB", "VBG"})]
    [DataRow("The computer is happy", (1.0f / 4.0f), new string[] {"DT", "NN", "VBZ", "JJ"})]
    public void ModifierVarietyTest(string text, float ex, string[] tags)
    {
        _nlpServiceMock.Setup(x => x.Tokenize(It.IsAny<string>())).Returns(WhitespaceTokenizer.INSTANCE.tokenize(text));
        _nlpServiceMock.Setup(x => x.Tag((WhitespaceTokenizer.INSTANCE.tokenize(text)))).Returns(tags);
        _sut = new FeatureExtractorService(_nlpServiceMock.Object, null);
        
        Assert.AreEqual(ex, _sut.ModifierVariety(text));
    }

    [TestMethod]
    [DataRow("Quick brown quick")]
    public void FamiliarityTest(string text)
    {
        IEnumerable<WordStatistics> mockedFile = new[]
        {
            new WordStatistics() { fam = 100, word = "BROWN" },
            new WordStatistics() { fam = 50, word = "QUICK" }
        };


        _nlpServiceMock.Setup(x => x.Tokenize(It.IsAny<string>())).Returns(WhitespaceTokenizer.INSTANCE.tokenize(text));
        _csvReader.Setup(x => x.ReadCSV<WordStatistics>(It.IsAny<String>())).Returns(mockedFile);
        _sut = new FeatureExtractorService(_nlpServiceMock.Object, _csvReader.Object);
        
        float result = _sut.Familiarity(text);
        Assert.AreEqual((200.0f / 3.0f), result);
    }
    
    [TestMethod]
    [DataRow("Quick brown quick")]
    public void AgeOfAcquisitionTest(string text)
    {
        
        IEnumerable<WordStatistics> mockedFile = new[]
        {
            new WordStatistics() { aoa = 35, word = "BROWN" },
            new WordStatistics() { aoa = 25, word = "QUICK" }
        };

        _nlpServiceMock.Setup(x => x.Tokenize(It.IsAny<string>())).Returns(WhitespaceTokenizer.INSTANCE.tokenize(text));
        _csvReader.Setup(x => x.ReadCSV<WordStatistics>(It.IsAny<string>())).Returns(mockedFile);
        _sut = new FeatureExtractorService(_nlpServiceMock.Object, _csvReader.Object);

        float result = _sut.AgeOfAcquisition(text);
        
        Assert.AreEqual((85.0f / 3.0f), result);
    }
}