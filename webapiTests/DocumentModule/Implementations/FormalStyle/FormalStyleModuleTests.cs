using Moq;
using webapi.Data.DTO;
using webapi.DocumentModule.Implementations.FormalStyle;
using webapi.DocumentModule.Implementations.FormalStyle.PythonModel;
using webapi.DocumentParsers;
using webapi.Python;

namespace webapiTests.DocumentModule.Implementations.FormalStyle;

[TestClass()]
public class FormalStyleModuleTests
{

    private Mock<PythonProcessFactory> _python;
    private FormalStyleModule _sut;

    [TestInitialize]
    public void Setup()
    {
        _python = new Mock<PythonProcessFactory>();
        _sut = new FormalStyleModule(_python.Object);
    }

    [TestMethod()]
    public void EvaluateNoParagraphsTest()
    {
        Mock<DocumentParser> parser = new Mock<DocumentParser>();
        parser.Setup(x => x.GetParagraphs()).Returns(new List<string>());

        ModuleResponse res = _sut.Evaluate(parser.Object);

        Assert.IsNotNull(res);
        Assert.AreEqual("formal style", res.Name);
        Assert.AreEqual(new decimal(0.0), res.Score);
    }

    [TestMethod()]
    public void EvaluateTest()
    {
        Mock<DocumentParser> parser = new Mock<DocumentParser>();
        Mock<PythonProcess> process = new Mock<PythonProcess>(null);
        parser.Setup(x => x.GetParagraphs()).Returns(new List<string>
        {
            "I can not do that",
            "."
        });
        _python.Setup(x => x.Build("./DocumentModule/Implementations/FormalStyle/PythonModel/formalize.py")).Returns(process.Object);
        process.Setup(x => x.Interact<ParagraphScore>("I can not do that")).Returns(new ParagraphScore()
        {
            CorrectedParagraph = " ",
            Score = 5.0f
        });
        process.Setup(x => x.Interact<ParagraphScore>(".")).Returns(new ParagraphScore()
        {
            CorrectedParagraph = ".",
            Score = 10.0f
        });
        process.Setup(x => x.Start()).Returns((Task) null);
        process.Setup(x => x.Dispose());
        string feedback = "<div class=\"entry\">                  <h2>Formal Style Feedback</h2>                  <h3>Problematic Paragraphs:</h3>                  <div class=\"body\">                    <ul class=\"par_list\">                        <li><h4>Original:</h4><p>I can not do that</p> <h4>Corrected:</h4> <p> </p> </li>                    </ul>                  </div>                </div>";

        ModuleResponse res = _sut.Evaluate(parser.Object);

        Assert.IsNotNull(res);
        Assert.AreEqual("Formal Style", res.Name);
        Assert.AreEqual(new decimal(75), res.Score);
        Assert.AreEqual(feedback, res.Response);
    }

    [TestMethod]
    public void AcceptedDocumentTypeTest()
    {
        Assert.AreEqual("ALL", _sut.AcceptedDocumentTypes[0]);
    }

    [TestMethod]
    public void TrainTest()
    {
        _sut.Train();
        Assert.IsNotNull(_sut);
    }
}
