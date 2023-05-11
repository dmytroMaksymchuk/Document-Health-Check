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
    [DataRow("Why does everyone get different.", 44.532d, 54.428)]
    public void FleschKincaidTest(String word, double low, double high)
    {
        Assert.IsTrue(low  < FeatureExtractor.FleschKincaid(word));
        Assert.IsTrue(high > FeatureExtractor.FleschKincaid(word));
    }
}

