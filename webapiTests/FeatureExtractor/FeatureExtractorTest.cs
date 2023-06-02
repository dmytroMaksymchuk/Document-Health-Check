using java.io;
using Moq;
using opennlp.tools.postag;
using opennlp.tools.tokenize;
using webapi.Data.Entities;
using webapi.FeatureExtractor;

namespace webapiTests.FeatureExtractor;

[TestClass]
public class FeatureExtractorTest
{
    
    private readonly POSModel _model  = new(new FileInputStream("../../../FeatureExtractor/TestFiles/en-pos-maxent.bin"));

    [TestMethod]
    [DataRow("camel", 2)]
    [DataRow("caramel", 3)]
    [DataRow("heuristic", 3)]
    [DataRow("tell", 1)]
    [DataRow("map", 1)]
    [DataRow("misapprehension", 5)]
    public void SyllableNumberTest(string word, int numSyl)
    {
        Assert.AreEqual(numSyl, FeatureExtractorService.GetNumberOfSyllablesEnglish(word));
    }

    [TestMethod]
    [DataRow("Why does everyone     get different.", 49.5d)]
    [DataRow("m awkdlawd mdkldamw rkmgklmg eklesfeslf", 66.4d)]
    public void FleschKincaidTest(string word, double score)
    {
        // Precondition: set non-file dependent tagger and tokenizer
        FeatureExtractorService.SetTokenizer(WhitespaceTokenizer.INSTANCE);

        Assert.IsTrue(score - (0.1f * score) < FeatureExtractorService.FleschKincaid(word));
        Assert.IsTrue(score + (0.1f * score) > FeatureExtractorService.FleschKincaid(word));
    }

    [TestMethod]
    [DataRow("The quick brown fox", 0.0f, new string[] {"DT", "JJ", "JJ", "NN"})]
    [DataRow("Foxy the fox is foxing along happily ever foxing", (3  / 9.0f), new string[] {"NNP", "DT", "NN", "VBZ", "VBG", "IN", "RB", "RB", "VBG"})]
    [DataRow("The computer is happy", (1.0f / 4.0f), new string[] {"DT", "NN", "VBZ", "JJ"})]
    public void VerTest(string text, float res, string[] tags)
    {
        // Mock Tagger
        var tokenizer = WhitespaceTokenizer.INSTANCE;
        // We cannot mock the POSmodel trivially because idk
        var tagger = new Mock<POSTaggerME>(_model);
        tagger.Setup(x => x.tag(tokenizer.tokenize(text))).Returns(tags);
        
        // Precondition: set non-file dependent tagger and tokenizer
        FeatureExtractorService.SetTokenizer(tokenizer);
        FeatureExtractorService.SetTagger(tagger.Object);
        
        Assert.AreEqual(res, FeatureExtractorService.NonModalVerbsRatio(text));
    }
    
    [TestMethod]
    [DataRow("I am testing happily", 11.60f)]
    [DataRow("Everyone loves writing unit tests, they are simply amazing", 8.49f)]
    [DataRow("This sentence makes no sense: akdklmawldkagknaowdnaw sdfsefseflsef", 14.23f)]
    public void GunningFogTest(string text, float ex)
    {
        FeatureExtractorService.SetTokenizer(WhitespaceTokenizer.INSTANCE);
        
        var res = FeatureExtractorService.GunningFog(text);
        Assert.IsTrue(ex > (0.1f * res) - res);
        Assert.IsTrue(ex < (0.1f * res) + res);
    }

    [TestMethod]
    [DataRow("The quick brown fox", (1.0f / 2.0f), new string[] {"DT", "JJ", "JJ", "NN"})]
    [DataRow("Foxy the fox is foxing along happily ever foxing", (2.0f  / 9.0f), new string[] {"NNP", "DT", "NN", "VBZ", "VBG", "IN", "RB", "RB", "VBG"})]
    [DataRow("The computer is happy", (1.0f / 4.0f), new string[] {"DT", "NN", "VBZ", "JJ"})]
    public void ModifierVarietyTest(string text, float ex, string[] tags)
    {
        var tokenizer = WhitespaceTokenizer.INSTANCE;
        
        var tagger = new Mock<POSTaggerME>(_model);
        tagger.Setup(x => x.tag(tokenizer.tokenize(text))).Returns(tags);
        
        FeatureExtractorService.SetTokenizer(tokenizer);
        FeatureExtractorService.SetTagger(tagger.Object);
        
        Assert.AreEqual(ex, FeatureExtractorService.ModifierVariety(text));
    }

    [TestMethod]
    [DataRow("Quick brown quick")]
    public void FamiliarityTest(string text)
    {
        
        var entityBrown = new WordStatistics() { fam = 100, word="BROWN" };
        var entityQuick = new WordStatistics() { fam = 50, word="QUICK" };
        var dictionary = new Dictionary<string, WordStatistics>()
        {
            {"BROWN", entityBrown },
            {"QUICK", entityQuick }
        };


        FeatureExtractorService.SetRecords(dictionary);
        
        FeatureExtractorService.SetTokenizer(WhitespaceTokenizer.INSTANCE);
        float result = FeatureExtractorService.Familiarity(text);
        Assert.AreEqual((200.0f / 3.0f), result);
    }
    
    [TestMethod]
    [DataRow("Quick brown quick")]
    public void AgeOfAcquisitionTest(string text)
    {
        
        var entityBrown = new WordStatistics() { fam = 100, word="BROWN", aoa = 35};
        var entityQuick = new WordStatistics() { fam = 50, word="QUICK", aoa = 25};

        var dictionary = new Dictionary<string, WordStatistics>()
        {
            {"BROWN", entityBrown },
            {"QUICK", entityQuick }
        };


        FeatureExtractorService.SetRecords(dictionary);

        FeatureExtractorService.SetTokenizer(WhitespaceTokenizer.INSTANCE);
        float result = FeatureExtractorService.AgeOfAcquisition(text);
        
        Assert.AreEqual((85.0f / 3.0f), result);
    }
}