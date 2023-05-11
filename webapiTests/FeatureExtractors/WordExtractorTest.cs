using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml.Packaging;
using Microsoft.AspNetCore.Http;
using webapi.Exceptions;
using webapi.FeatureExtractors;

namespace webapi.Tests
{
    [TestClass]
    public class WordFeatureExtractorTests
    {
        // 
        private const string ValidDocxPath = "../../../FeatureExtractors/TestFiles/valid.docx";
        private const string InvalidFileTypePath = "../../../FeatureExtractors/TestFiles/invalid.txt";

        [TestMethod]
        public void TestGetListOfParagraphs()
        {
            using var stream = new FileStream(ValidDocxPath, FileMode.Open);
            var file = new FormFile(stream, 0, stream.Length, null, Path.GetFileName(ValidDocxPath));
            var featureExtractor = new WordFeatureExtractor(file);
            var paragraphs = featureExtractor.getListOfParagraphs().ToList();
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
            Assert.ThrowsException<InvalidFileTypeException>(() => new WordFeatureExtractor(file));
        }
    }
}