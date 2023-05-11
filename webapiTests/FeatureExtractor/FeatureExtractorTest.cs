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
    public void SyllableNumberTest()
    {
        var map = new Dictionary<string, int>();
        map.Add("camel", 2);
        map.Add("caramel", 3);
        map.Add("heuristic", 3);
        map.Add("tell", 1);
        map.Add("map", 1);
        map.Add("misapprehension", 5);

        foreach (KeyValuePair<String, int> entry in map)
        {
            Assert.AreEqual(entry.Value, FeatureExtractor.getNumberOfSyllables(entry.Key));
        }
    }
}

