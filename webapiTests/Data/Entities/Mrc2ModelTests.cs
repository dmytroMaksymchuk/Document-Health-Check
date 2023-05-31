using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using webapi.Data;
using webapi.Data.Entities;

namespace webapiTests.Data.Entities
{

    [TestClass]
    public class Mrc2ModelTests
    {

        [TestMethod]
        public void Mrc2ModelTest()
        {
            var model = new Mrc2Model
            {
                Aoa = 1,
                Fam = 2,
                Word = "word1"
            };

            Assert.IsNotNull(model);
            Assert.AreEqual(1, model.Aoa);
            Assert.AreEqual(2, model.Fam);
            Assert.AreEqual("word1", model.Word);

            model.Aoa = 22;
            model.Fam = -79;
            model.Word = "";

            Assert.AreEqual(22, model.Aoa);
            Assert.AreEqual(-79, model.Fam);
            Assert.AreEqual("", model.Word);
        }
    }
}
