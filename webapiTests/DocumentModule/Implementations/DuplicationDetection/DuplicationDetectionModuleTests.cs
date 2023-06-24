using Moq;
using webapi.Data.DTO;
using webapi.DocumentModule.Implementations.DuplicationDetection;
using webapi.DocumentModule.Implementations.FormalStyle.PythonModel;
using webapi.DocumentParsers;
using webapi.Python;

namespace webapiTests.DocumentModule.Implementations.DuplicationDetection;

[TestClass()]
public class DuplicationDetectionModuleTests
{
    private DuplicationDetectionModule _sut;

    private Mock<PythonProcessFactory> _python;

    [TestInitialize]
    public void Setup()
    {
        _python = new Mock<PythonProcessFactory>();
        _sut = new DuplicationDetectionModule(_python.Object);
    }

    [TestMethod()]
    public void EvaluateTest()
    {
        Mock<DocumentParser> parser = new Mock<DocumentParser>();
        Mock<PythonProcess> process = new Mock<PythonProcess>(null);
        parser.Setup(x => x.GetParagraphs()).Returns(new List<string>
        {
            "I can not do that",
            ".",
            "wow"
        });
        _python.Setup(x => x.Build("./DocumentModule/Implementations/DuplicationDetection/PythonModel/evaluate.py")).Returns(process.Object);
        process.Setup(x => x.Interact<SimilarityDTO>("I can not do that", ".")).Returns(new SimilarityDTO()
        {
            similarity = 0.3f
        });
        process.Setup(x => x.Interact<SimilarityDTO>("I can not do that", "wow")).Returns(new SimilarityDTO()
        {
            similarity = 0.7f
        });
        process.Setup(x => x.Interact<SimilarityDTO>(".", "wow")).Returns(new SimilarityDTO()
        {
            similarity = 0.8f
        });

        process.Setup(x => x.Start()).Returns((Task)null);
        process.Setup(x => x.Dispose());
        string feedback = "<div class=\"entry\">                  <h2>Duplication Detection Feedback</h2>                  <h3>These paragraphs are similar</h3>                  <div class=\"body\">                    <ul class=\"par_list\">                        <h4>Similarity is 90%</h4>                        <ol type=\"a\" class=\"py-2\">                            <li class=\"py-2\">.</li>                            <li class=\"py-2\">wow</li>                        </ol>                        <h4>Similarity is 85%</h4>                        <ol type=\"a\" class=\"py-2\">                            <li class=\"py-2\">I can not do that</li>                            <li class=\"py-2\">wow</li>                        </ol>                    </ul>                  </div>                </div>";

        ModuleResponse res = _sut.Evaluate(parser.Object);

        Assert.IsNotNull(res);
        Assert.AreEqual("Duplication Detection", res.Name);
        Assert.AreEqual(new decimal(45.4780631297596), res.Score);
        Assert.AreEqual(feedback, res.Response);
    }

    [TestMethod()]
    public void EvaluateToLittleParagraphsTest()
    {
        Mock<DocumentParser> parser = new Mock<DocumentParser>();
        parser.Setup(x => x.GetParagraphs()).Returns(new List<string>());

        ModuleResponse res = _sut.Evaluate(parser.Object);

        Assert.IsNotNull(res);
        Assert.AreEqual("Duplication Detection", res.Name);
        Assert.AreEqual(new decimal(100), res.Score);
        Assert.AreEqual("Too few paragraphs to detect duplication", res.Response);
    }

    [TestMethod()]
    public void AcceptedDocumentsTest()
    {
        Assert.AreEqual("ALL", _sut.AcceptedDocumentTypes[0]);
    }
}
