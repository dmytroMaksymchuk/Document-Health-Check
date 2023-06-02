using webapi.Data.Entities;

namespace webapiTests.Data.Entities
{

    [TestClass]
    public class Mrc2ModelTests
    {

        [TestMethod]
        public void Mrc2ModelTest()
        {
            var model = new WordStatistics
            {
                aoa = 1,
                fam = 2,
                word = "word1"
            };

            Assert.IsNotNull(model);
            Assert.AreEqual(1, model.aoa);
            Assert.AreEqual(2, model.fam);
            Assert.AreEqual("word1", model.word);

            model.aoa = 22;
            model.fam = -79;
            model.word = "";

            Assert.AreEqual(22, model.aoa);
            Assert.AreEqual(-79, model.fam);
            Assert.AreEqual("", model.word);
        }
    }
}
