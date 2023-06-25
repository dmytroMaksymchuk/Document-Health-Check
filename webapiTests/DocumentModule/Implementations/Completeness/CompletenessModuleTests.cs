using Microsoft.Extensions.Configuration;
using Moq;
using webapi.DocumentModule.Implementations.Completeness;
using webapi.DocumentParsers;
using webapi.Python;

namespace webapiTests.DocumentModule.Implementations.Completeness;

[TestClass()]
public class CompletenessModuleTests
{

    private Mock<DocumentParser> _documentParserMock;

    [TestInitialize]
    public void Initialize()
    {
        _documentParserMock = new Mock<DocumentParser>();
    }

    [TestMethod]
    public void EvaluateMetaDataShouldReturnCorrectScoreAndFeedback()
    {
        // Arrange
        var docMock = new Mock<DocumentParser>();
        docMock.Setup(d => d.GetTitlePageMetaData()).Returns(new List<string>
        {
            "Version: 1.0",
            "Status: Final",
            "Approver: John Doe",
            "Author: Jane Smith"
        });
        docMock.Setup(d => d.GetDocumentHistoryTable()).Returns(new List<IEnumerable<string>>
        {
            new List<string>
            {
                "Version", "Date", "Author", "Status", "Comment"
            },
            new List<string>
            {
                "1.0", "2023-06-14", "John Doe", "Completed", "Initial version"
            }
        });

        var factoryMock = new Mock<PythonProcessFactory>();
        var configMock = new Mock<ConfigurationBuilder>();
        var completenessModule = new CompletenessModule(factoryMock.Object, configMock.Object);

        // Act
        var result = completenessModule.EvaluateMetaData(docMock.Object);

        // Assert
        Assert.AreEqual("MetaData", result.Name);
        Assert.AreEqual(100, result.Score);
    }
    [TestMethod]
    public void CheckVersionVersionIsNotSetReturnsZeroScoreAndFeedback()
    {
        // Arrange
        List<string> feedback = new List<string>();
        double latestVersion = 1.2;
        var factoryMock = new Mock<PythonProcessFactory>();
        var configMock = new Mock<ConfigurationBuilder>();
        var completenessModule = new CompletenessModule(factoryMock.Object, configMock.Object);
        // Act
        double score = completenessModule.CheckVersion("Version: ", latestVersion, ref feedback);

        // Assert
        Assert.AreEqual(5, score);
        Assert.AreEqual("Version is not a number. \n", feedback[0]);
    }

    [TestMethod]
    public void CheckVersionVersionIsNotANumberReturns5ScoreAndFeedback()
    {
        // Arrange
        List<string> feedback = new List<string>();
        double latestVersion = 1.2;
        var factoryMock = new Mock<PythonProcessFactory>();
        var configMock = new Mock<ConfigurationBuilder>();
        var completenessModule = new CompletenessModule(factoryMock.Object, configMock.Object);
        // Act
        double score = completenessModule.CheckVersion("Version: abc", latestVersion, ref feedback);

        // Assert
        Assert.AreEqual(5, score);
        Assert.AreEqual("Version is not a number. \n", feedback[0]);
    }

    [TestMethod]
    public void CheckVersionVersionNotGreaterThanOneReturnsScoreAndFeedback()
    {
        // Arrange
        List<string> feedback = new List<string>();
        double latestVersion = 1.2;
        var factoryMock = new Mock<PythonProcessFactory>();
        var configMock = new Mock<ConfigurationBuilder>();
        var completenessModule = new CompletenessModule(factoryMock.Object, configMock.Object);
        // Act
        double score = completenessModule.CheckVersion("Version: 0.5", latestVersion, ref feedback);

        // Assert
        Assert.AreEqual(5, score);
        Assert.AreEqual("Version does not match the latest version in document history. \n", feedback[0]);
    }

    [TestMethod]
    public void CheckVersionVersionDoesNotMatchLatestVersionReturnsScoreAndFeedback()
    {
        // Arrange
        List<string> feedback = new List<string>();
        double latestVersion = 1.2;
        var factoryMock = new Mock<PythonProcessFactory>();
        var configMock = new Mock<ConfigurationBuilder>();
        var completenessModule = new CompletenessModule(factoryMock.Object, configMock.Object);
        // Act
        double score = completenessModule.CheckVersion("Version: 1.1", latestVersion, ref feedback);

        // Assert
        Assert.AreEqual(5, score);
        Assert.AreEqual("Version does not match the latest version in document history. \n", feedback[0]);
    }

    [TestMethod]
    public void CheckVersionVersionMatchesLatestVersionReturnsScoreAndNoFeedback()
    {
        // Arrange
        List<string> feedback = new List<string>();
        double latestVersion = 1.2;
        var factoryMock = new Mock<PythonProcessFactory>();
        var configMock = new Mock<ConfigurationBuilder>();
        var completenessModule = new CompletenessModule(factoryMock.Object, configMock.Object);

        // Act
        double score = completenessModule.CheckVersion("Version: 1.2", latestVersion, ref feedback);

        // Assert
        Assert.AreEqual(20, score);
        Assert.AreEqual(0, feedback.Count);
    }

    [TestMethod]
    public void CheckDocumentHistoryEmptyTableReturnsZeroScore()
    {
        // Arrange
        List<string> feedback = new List<string>();
        var table = new List<IEnumerable<string>>();
        var factoryMock = new Mock<PythonProcessFactory>();
        var configMock = new Mock<ConfigurationBuilder>();
        var completenessModule = new CompletenessModule(factoryMock.Object, configMock.Object);
        // Act
        double score = completenessModule.CheckDocumentHistory(table, ref feedback);

        // Assert
        Assert.AreEqual(0, score);
    }

}
