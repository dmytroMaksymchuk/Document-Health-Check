using webapi.DocumentModule.Implementations.FormalStyle.PythonModel;

namespace webapiTests.DocumentModule.Implementations.FormalStyle.PythonModel;

[TestClass()]
public class ParagraphScoreTests
{
    [TestMethod()]
    public void ParagraphScoreTest()
    {
        ParagraphScore score = new ParagraphScore
        {
            CorrectedParagraph = "79", 
            Score = 7.9f
        };

        Assert.IsNotNull(score);
        Assert.AreEqual(7.9f, score.Score);
        Assert.AreEqual("79", score.CorrectedParagraph);

        score.CorrectedParagraph = "7.9";
        score.Score = 7f;

        Assert.IsNotNull(score);
        Assert.AreEqual(7f, score.Score);
        Assert.AreEqual("7.9", score.CorrectedParagraph);
    }
}
