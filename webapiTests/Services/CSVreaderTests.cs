using webapi.Data.Entities;
using webapi.Exceptions;
using webapi.Services;

namespace webapiTests.Services;

[TestClass()]
public class CSVreaderTests
{
    [TestMethod()]
    public void CSVreaderNoFileTest()
    {
        CSVreader reader = new CSVreader();

        var ex = Assert.ThrowsException<ReadFeatureExtractionException>(() =>
        {
            reader.ReadCSV<string>("impossibleFileName");
        });

        Assert.AreEqual(ex.Message, "Could not read the file");
        Assert.IsNotNull(ex.InnerException);
    }

    [TestMethod()]
    public void CSVreaderIncorrectFileTest()
    {
        CSVreader reader = new CSVreader();

        var ex = Assert.ThrowsException<ReadFeatureExtractionException>(() =>
        {
            reader.ReadCSV<string>("../../../Services/TestFiles/Test.docx");
        });

        Assert.AreEqual(ex.Message, "Could not read the file");
        Assert.IsNotNull(ex.InnerException);
    }

    [TestMethod()]
    public void CSVreaderCorrectFile()
    {
        CSVreader reader = new CSVreader();

        IEnumerable<WordStatistics> result = reader.ReadCSV<WordStatistics>("../../../Services/TestFiles/Test.csv");

        Assert.IsNotNull(result);
        Assert.AreEqual(result.Count(), 1);
        Assert.AreEqual(result.ElementAt(0).aoa, 0);
    }
}