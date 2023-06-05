using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Http;
using webapi.DocumentParsers;
using webapi.Exceptions;
using Path = System.IO.Path;

namespace webapiTests.DocumentParsers
{
    [TestClass]
    public class WordDocumentParserTests
    {
        
        private const string ValidDocxPath = "../../../DocumentParsers/TestFiles/valid.docx";
        private const string ComplexDocxPath = "../../../DocumentParsers/TestFiles/complex.docx";
        private const string NumberedListDocxPath = "../../../DocumentParsers/TestFiles/numberedList.docx";
        private const string InvalidFileTypePath = "../../../DocumentParsers/TestFiles/invalid.txt";

        [TestMethod]
        public void TestGetListOfParagraphs()
        {
            using var stream = new FileStream(ValidDocxPath, FileMode.Open);
            var file = new FormFile(stream, 0, stream.Length, null, Path.GetFileName(ValidDocxPath));
            var featureExtractor = new WordDocumentParser(file);
            var paragraphs = featureExtractor.GetParagraphs().ToList();
            Assert.AreEqual(3, paragraphs.Count);
            Assert.AreEqual("This is the first paragraph.", paragraphs[0]);
            Assert.AreEqual("This is the second paragraph.", paragraphs[1]);
            Assert.AreEqual("This is the third paragraph.", paragraphs[2]);
        }
        [TestMethod]
        public void TestInvalidFileType()
        {
            using var stream = new FileStream(InvalidFileTypePath, FileMode.Open);
            var file = new FormFile(stream, 0, stream.Length, null, Path.GetFileName(InvalidFileTypePath));
            Assert.ThrowsException<UnsupportedFileTypeException>(() => new WordDocumentParser(file));
        }

        [TestMethod]
        public void JustTextWithLists()
        {
            using var stream = new FileStream(ComplexDocxPath, FileMode.Open);
            var file = new FormFile(stream, 0, stream.Length, null, Path.GetFileName(ComplexDocxPath));
            var parser = new WordDocumentParser(file);

            IEnumerable<KeyValuePair<string, string>> elements = parser.JustText();
            Assert.IsTrue(elements.Any(x => x.Key.StartsWith("list")));
        }

        [TestMethod]
        public void CountListItems()
        {
            using var stream = new FileStream(ComplexDocxPath, FileMode.Open);
            var file = new FormFile(stream, 0, stream.Length, null, Path.GetFileName(ComplexDocxPath));
            var parser = new WordDocumentParser(file);

            IEnumerable<KeyValuePair<string, string>> elements = parser.JustText();
            Assert.AreEqual(elements.Count(x => x.Key.StartsWith("list")), 6);
        }

        [TestMethod]
        public void TestNumberedList()
        {
            using var stream = new FileStream(NumberedListDocxPath, FileMode.Open);
            var file = new FormFile(stream, 0, stream.Length, null, Path.GetFileName(NumberedListDocxPath));
            var parser = new WordDocumentParser(file);

            IEnumerable<KeyValuePair<string, string>> elements = parser.JustText().Where(x => x.Key.StartsWith("list"));

            Assert.AreEqual("list0", elements.ElementAt(0).Key);
            Assert.AreEqual("list0", elements.ElementAt(1).Key);
            Assert.AreEqual("list1", elements.ElementAt(2).Key);
            Assert.AreEqual("list2", elements.ElementAt(3).Key);
        }

        [TestMethod]
        public void TestLists()
        {
            using var stream = new FileStream(ComplexDocxPath, FileMode.Open);
            var file = new FormFile(stream, 0, stream.Length, null, Path.GetFileName(ComplexDocxPath));
            var parser = new WordDocumentParser(file);

            IEnumerable<KeyValuePair<string, string>> elements = parser.JustText().Where(x => x.Key.StartsWith("list"));
            var expectedKeys = new string[] { "list0", "list1", "list0", "list1", "list1", "list1" };
            var expectedValues = new string[] { "I1", "I2", "I3", "I4", "I5", "I6" };
            for (int i = 0; i < expectedKeys.Length; i ++)
            {
                Assert.AreEqual(expectedKeys[i], elements.ElementAt(i).Key);
            }
        }

        [TestMethod]
        public void TestHeadings1()
        {
            using var stream = new FileStream(ComplexDocxPath, FileMode.Open);
            var file = new FormFile(stream, 0, stream.Length, null, Path.GetFileName(ComplexDocxPath));
            var parser = new WordDocumentParser(file);

            IEnumerable<KeyValuePair<string, string>> elements = parser.JustText();
            Assert.AreEqual(elements.Where(x => x.Key.StartsWith("heading1")).Select(x => x.Value).First(), "This is heading 1" );
        }

        [TestMethod]
        public void TestHeadings2()
        {
            using var stream = new FileStream(ComplexDocxPath, FileMode.Open);
            var file = new FormFile(stream, 0, stream.Length, null, Path.GetFileName(ComplexDocxPath));
            var parser = new WordDocumentParser(file);

            IEnumerable<string> elements = parser.GetHeadings();
            Assert.AreEqual(elements.Count(), 2);
        }

        [TestMethod]
        public void TestNoParagraphsNoLists()
        {
            using var stream = new FileStream(ValidDocxPath, FileMode.Open);
            var file = new FormFile(stream, 0, stream.Length, null, Path.GetFileName(ValidDocxPath));
            var parser = new WordDocumentParser(file);
            var headings = parser.GetHeadings();
            var listItems = parser.JustText().Where(x => x.Key.StartsWith("list"));

            Assert.IsTrue(headings.Count() == 0);
            Assert.IsTrue(listItems.Count() == 0);
        }

        [TestMethod]
        public void EmptyParagraphTests()
        {
            using var stream = new FileStream(ComplexDocxPath, FileMode.Open);
            var file = new FormFile(stream, 0, stream.Length, null, Path.GetFileName(ComplexDocxPath));
            var parser = new WordDocumentParser(file);

            var p = new Paragraph()
            {
                ParagraphProperties = null
            };

            Assert.IsNull(parser.GetPlainParagraph(p));
            Assert.IsNull(parser.GetHeadingFromParagraph(p));
            Assert.IsNull(parser.GetListItemFromParagraph(p));
        }

        [TestMethod]
        public void TestParagraphStylingNoText()
        {
            using var stream = new FileStream(ComplexDocxPath, FileMode.Open);
            var file = new FormFile(stream, 0, stream.Length, null, Path.GetFileName(ComplexDocxPath));
            var parser = new WordDocumentParser(file);

            var p = new Paragraph()
            {
                ParagraphProperties = new ParagraphProperties()
                {
                    ParagraphStyleId = new ParagraphStyleId()
                    {
                        Val = "Heading1"
                    },
                    NumberingProperties = new NumberingProperties()
                }
            };


            Assert.IsNull(parser.GetPlainParagraph(p));
            Assert.IsNull(parser.GetHeadingFromParagraph(p));
            Assert.IsNull(parser.GetListItemFromParagraph(p));
        }
    }
}