using Microsoft.VisualStudio.TestTools.UnitTesting;
using webapi.DocumentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace webapi.DocumentModule.Tests
{
    [TestClass()]
    public class ModuleResponseTests
    {

        [TestMethod()]
        public void EqualsTest()
        {
            ModuleResponse a = new ModuleResponse();
            a.Add("Readability", 9.0f);
            a.Add("Concisness", 5.0f);
            a.Add("Completeness", 6.5f);

            ModuleResponse b = new ModuleResponse();
            b.Add("Concisness", 5.0f);
            b.Add("Completeness", 6.5f);
            b.Add("Readability", 9.0f);

            Assert.IsTrue(a.Equals(b));
        }

        [TestMethod()]
        public void NotEquals1Test()
        {
            ModuleResponse a = new ModuleResponse();
            a.Add("Concisness", 5.0f);
            a.Add("Completeness", 6.5f);

            ModuleResponse b = new ModuleResponse();
            b.Add("Concisness", 5.0f);
            b.Add("Completeness", 6.5f);
            b.Add("Readability", 9.0f);

            Assert.IsFalse(a.Equals(b));
        }

        [TestMethod()]
        public void NotEquals2Test()
        {
            ModuleResponse a = new ModuleResponse();
            a.Add("Concisness", 5.0f);
            a.Add("Completeness", 6.5f);

            ModuleResponse b = new ModuleResponse();
            b.Add("Concisness", 2.0f);
            b.Add("Completeness", 6.5f);

            Assert.IsFalse(a.Equals(b));
        }

        [TestMethod()]
        public void UnionDifferentKeysTest() 
        {
            ModuleResponse a = new ModuleResponse();
            a.Add("Engagement", 4.4f);
            a.Add("Jargon", 5.7f);

            ModuleResponse b = new ModuleResponse();
            b.Add("Readability", 4.4f);
            b.Add("Appendix", 5.7f);

            ModuleResponse c = new ModuleResponse();
            c.Add("Engagement", 4.4f);
            c.Add("Jargon", 5.7f);
            c.Add("Readability", 4.4f);
            c.Add("Appendix", 5.7f);

            Assert.AreEqual(c, a + b);
        }

        [TestMethod()]
        public void UnionSameKeysTest()
        {
            ModuleResponse a = new ModuleResponse();
            a.Add("Engagement", 4.4f);
            a.Add("Jargon", 5.7f);

            ModuleResponse b = new ModuleResponse();
            b.Add("Engagement", 4.4f);
            b.Add("Sth Else", 5.7f);


            Assert.ThrowsException<ArgumentException>(() => a + b);
        }

        [TestMethod()]
        public void ToStringTest()
        {
            ModuleResponse res = new ModuleResponse();
            res.Add("Engagement", 4.4f);
            res.Add("Jargon", 5.7f);

            Assert.IsTrue(res.ToString().Contains("'Engagement': 4.4,\n"));
        }
    }
}