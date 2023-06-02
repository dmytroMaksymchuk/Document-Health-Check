using webapi.Data.Entities;

namespace webapiTests.Data.Entities
{
    [TestClass]
    public class CearModelTests
    {

        [TestMethod]
        public void CearModelTest()
        {
            var model = new ReadabilityStatistics
            {
                Excerpt = "wow",
                LexileBand = "band"
            };

            Assert.IsNotNull(model);
            Assert.AreEqual("wow", model.Excerpt);
            Assert.AreEqual("band", model.LexileBand);

            model.Excerpt = "kek";
            model.LexileBand = "";

            Assert.AreEqual("kek", model.Excerpt);
            Assert.AreEqual("", model.LexileBand);
        }
    }
}
