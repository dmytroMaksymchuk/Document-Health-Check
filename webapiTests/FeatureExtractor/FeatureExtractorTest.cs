using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using webapi.FeatureExtractors;

[TestClass]
public class FeatureExtractorTest
{
    [TestMethod]
    [DataRow("camel", 2)]
    [DataRow("caramel", 3)]
    [DataRow("heuristic", 3)]
    [DataRow("tell", 1)]
    [DataRow("map", 1)]
    [DataRow("misapprehension", 5)]
    public void SyllableNumberTest(String word, int numSyl)
    {
        Assert.AreEqual(numSyl, FeatureExtractor.getNumberOfSyllables(word));
    }

    [TestMethod]
    [DataRow("Why does everyone     get different.", 49.5d)]
    [DataRow("m awkdlawd mdkldamw rkmgklmg eklesfeslf", 66.4d)]
    public void FleschKincaidTest(String word, double score)
    {
        Assert.IsTrue(score - (0.1d * score) < FeatureExtractor.FleschKincaid(word));
        Assert.IsTrue(score + (0.1d * score) > FeatureExtractor.FleschKincaid(word));
    }
}

