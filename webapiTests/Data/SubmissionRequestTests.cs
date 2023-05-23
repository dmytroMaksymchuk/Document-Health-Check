using Microsoft.AspNetCore.Http;
using webapi.Data;
using webapi.Data.DTO;

namespace webapi.NewFolder.Tests
{
    [TestClass()]
    public class SubmissionRequestTests
    {
        [TestMethod()]
        public void GetterTest()
        {
            IFormFile file = new FormFile(Stream.Null, 0, 0, "x", "x");
            Dictionary<String, decimal> dict = new()
            {
                { "kek", new decimal(0.2) }
            };
            SubmissionRequest req = new SubmissionRequest(file, dict);

            Assert.IsNotNull(req);
            Assert.AreEqual(file, req.GetFile());
            Assert.AreEqual(dict, req.GetModuleWeights());
        }

        [TestMethod()]
        public void EqualsTest()
        {
            IFormFile file1 = new FormFile(Stream.Null, 0, 0, "x", "x");
            Dictionary<String, decimal> dict1 = new()
            {
                { "kek", new decimal(0.2) }
            };
            SubmissionRequest req1 = new SubmissionRequest(file1, dict1);

            IFormFile file2 = new FormFile(Stream.Null, 0, 0, "x", "x");
            Dictionary<String, decimal> dict2 = new()
            {
                { "kek", new decimal(0.2) }
            };
            SubmissionRequest req2 = new SubmissionRequest(file2, dict2);

            IFormFile file3 = new FormFile(Stream.Null, 0, 0, "x", "x");
            Dictionary<String, decimal> dict3 = new()
            {
                { "kek", new decimal(33237246.4) }
            };
            SubmissionRequest req3 = new SubmissionRequest(file3, dict3);

            Assert.AreEqual(req1, req1);
            Assert.AreEqual(req1, req2);
            Assert.AreNotEqual(req1, req3);
            Assert.AreNotEqual(null, req1);
        }
    }
}