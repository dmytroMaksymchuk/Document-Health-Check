using Microsoft.VisualStudio.TestTools.UnitTesting;
using webapi.DocumentModule.Implementations.Completeness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Moq;
using webapi.DocumentModule.Implementations.DuplicationDetection;
using webapi.Python;
using webapi.DocumentParsers;

namespace webapi.DocumentModule.Implementations.Completeness.Tests
{
    [TestClass()]
    public class CompletenessModuleTests
    {

        private Mock<DocumentParser> documentParserMock;

        [TestInitialize]
        public void Initialize()
        {
            documentParserMock = new Mock<DocumentParser>();
        }

        [TestMethod]
        public void EvaluateMetaData_ShouldReturnCorrectScoreAndFeedback()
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
            Assert.AreEqual(85, result.Score);
        }
        [TestMethod]
        public void CheckVersion_VersionIsNotSet_ReturnsZeroScoreAndFeedback()
        {
            // Arrange
            string feedback = "";
            double latestVersion = 1.2;
            var factoryMock = new Mock<PythonProcessFactory>();
            var configMock = new Mock<ConfigurationBuilder>();
            var completenessModule = new CompletenessModule(factoryMock.Object, configMock.Object);
            // Act
            double score = completenessModule.CheckVersion("Version: ", latestVersion, ref feedback);

            // Assert
            Assert.AreEqual(0, score);
            Assert.AreEqual("Version is not set. \n", feedback);
        }

        [TestMethod]
        public void CheckVersion_VersionIsNotANumber_Returns5ScoreAndFeedback()
        {
            // Arrange
            string feedback = "";
            double latestVersion = 1.2;
            var factoryMock = new Mock<PythonProcessFactory>();
            var configMock = new Mock<ConfigurationBuilder>();
            var completenessModule = new CompletenessModule(factoryMock.Object, configMock.Object);
            // Act
            double score = completenessModule.CheckVersion("Version: abc", latestVersion, ref feedback);

            // Assert
            Assert.AreEqual(5, score);
            Assert.AreEqual("Version is not a number. \n", feedback);
        }

        [TestMethod]
        public void CheckVersion_VersionNotGreaterThanOne_ReturnsScoreAndFeedback()
        {
            // Arrange
            string feedback = "";
            double latestVersion = 1.2;
            var factoryMock = new Mock<PythonProcessFactory>();
            var configMock = new Mock<ConfigurationBuilder>();
            var completenessModule = new CompletenessModule(factoryMock.Object, configMock.Object);
            // Act
            double score = completenessModule.CheckVersion("Version: 0.5", latestVersion, ref feedback);

            // Assert
            Assert.AreEqual(5, score);
            Assert.AreEqual("Version is not greater than 1. \nVersion does not match the latest version in document history. \n", feedback);
        }

        [TestMethod]
        public void CheckVersion_VersionDoesNotMatchLatestVersion_ReturnsScoreAndFeedback()
        {
            // Arrange
            string feedback = "";
            double latestVersion = 1.2;
            var factoryMock = new Mock<PythonProcessFactory>();
            var configMock = new Mock<ConfigurationBuilder>();
            var completenessModule = new CompletenessModule(factoryMock.Object, configMock.Object);
            // Act
            double score = completenessModule.CheckVersion("Version: 1.1", latestVersion, ref feedback);

            // Assert
            Assert.AreEqual(10, score);
            Assert.AreEqual("Version does not match the latest version in document history. \n", feedback);
        }

        [TestMethod]
        public void CheckVersion_VersionMatchesLatestVersion_ReturnsScoreAndNoFeedback()
        {
            // Arrange
            string feedback = "";
            double latestVersion = 1.2;
            var factoryMock = new Mock<PythonProcessFactory>();
            var configMock = new Mock<ConfigurationBuilder>();
            var completenessModule = new CompletenessModule(factoryMock.Object, configMock.Object);

            // Act
            double score = completenessModule.CheckVersion("Version: 1.2", latestVersion, ref feedback);

            // Assert
            Assert.AreEqual(20, score);
            Assert.AreEqual("", feedback);
        }

        [TestMethod]
        public void CheckDocumentHistory_EmptyTable_ReturnsZeroScore()
        {
            // Arrange
            string feedback = "";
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
}