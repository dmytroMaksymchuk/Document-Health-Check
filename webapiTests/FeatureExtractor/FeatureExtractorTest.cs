using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Moq;
using opennlp.tools.postag;
using opennlp.tools.tokenize;
using webapi.FeatureExtractors;

[TestClass]
public class FeatureExtractorTest
{

    private FeatureExtractorService sut;


    [TestInitialize]
    public void Setup()
    {
        sut = new FeatureExtractorService();
    }
    
    [TestMethod]
    [DataRow("camel", 2)]
    [DataRow("caramel", 3)]
    [DataRow("heuristic", 3)]
    [DataRow("tell", 1)]
    [DataRow("map", 1)]
    [DataRow("misapprehension", 5)]
    public void SyllableNumberTest(String word, int numSyl)
    {
        Assert.AreEqual(numSyl, sut.GetNumberOfSyllables(word));
    }

    [TestMethod]
    [DataRow("Why does everyone     get different.", 49.5d)]
    [DataRow("m awkdlawd mdkldamw rkmgklmg eklesfeslf", 66.4d)]
    public void FleschKincaidTest(String word, double score)
    {
        // Precondition: set non-file dependent tagger and tokenizer
        sut.SetTokenizer(WhitespaceTokenizer.INSTANCE);

        Assert.IsTrue(score - (0.1f * score) < sut.FleschKincaid(word));
        Assert.IsTrue(score + (0.1f * score) > sut.FleschKincaid(word));
    }
}

