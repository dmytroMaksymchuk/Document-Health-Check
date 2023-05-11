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
        public void testEquals()
        {
            ModuleResponse a = new ModuleResponse();
            a.add("Readability", 9.0f);
            a.add("Concisness", 5.0f);
            a.add("Completeness", 6.5f);

            ModuleResponse b = new ModuleResponse();
            b.add("Concisness", 5.0f);
            b.add("Completeness", 6.5f);
            b.add("Readability", 9.0f);

            Assert.IsTrue(a.Equals(b));
        }

        [TestMethod()]
        public void testNotEquals1()
        {
            ModuleResponse a = new ModuleResponse();
            a.add("Concisness", 5.0f);
            a.add("Completeness", 6.5f);

            ModuleResponse b = new ModuleResponse();
            b.add("Concisness", 5.0f);
            b.add("Completeness", 6.5f);
            b.add("Readability", 9.0f);

            Assert.IsFalse(a.Equals(b));
        }

        [TestMethod()]
        public void testNotEquals2()
        {
            ModuleResponse a = new ModuleResponse();
            a.add("Concisness", 5.0f);
            a.add("Completeness", 6.5f);

            ModuleResponse b = new ModuleResponse();
            b.add("Concisness", 2.0f);
            b.add("Completeness", 6.5f);

            Assert.IsFalse(a.Equals(b));
        }

        [TestMethod()]
        public void testUnionDifferentKeys() 
        {
            ModuleResponse a = new ModuleResponse();
            a.add("Engagement", 4.4f);
            a.add("Jargon", 5.7f);

            ModuleResponse b = new ModuleResponse();
            b.add("Readability", 4.4f);
            b.add("Appendix", 5.7f);

            ModuleResponse c = new ModuleResponse();
            c.add("Engagement", 4.4f);
            c.add("Jargon", 5.7f);
            c.add("Readability", 4.4f);
            c.add("Appendix", 5.7f);

            Assert.AreEqual(c, a + b);
        }

        [TestMethod()]
        public void testUnionSameKeys()
        {
            ModuleResponse a = new ModuleResponse();
            a.add("Engagement", 4.4f);
            a.add("Jargon", 5.7f);

            ModuleResponse b = new ModuleResponse();
            b.add("Engagement", 4.4f);
            b.add("Sth Else", 5.7f);


            Assert.ThrowsException<ArgumentException>(() => a + b);
        }
    }
}