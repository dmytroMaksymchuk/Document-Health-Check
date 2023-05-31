using webapi.Data.DTO;

namespace webapiTests.Data
{
    [TestClass()]
    public class ModuleResponseTests
    {

        [TestMethod()]
        public void EqualsTest()
        {
            ModuleResponse m1 = new ModuleResponse("m1", new decimal(44.00));
            ModuleResponse m2 = new ModuleResponse("m1", new decimal(44.00));
            ModuleResponse m3 = new ModuleResponse("m2", new decimal(33.0), new List<ModuleResponse>
            {
                m1, m2
            });

            Assert.AreEqual(m1, m1);
            Assert.AreEqual(m1, m2);
            Assert.AreNotEqual(m1, null);
            Assert.AreNotEqual(m1, new object());
            Assert.AreNotEqual(m1, m3);
        }

        [TestMethod()]
        public void GetterTest()
        {
            ModuleResponse m1 = new ModuleResponse("m1", new decimal(44.00));

            Assert.AreEqual(m1.Name, "m1");
            Assert.AreEqual(m1.Score, new decimal(44.00));
            CollectionAssert.AreEquivalent(m1.SubModules, new List<ModuleResponse>());
        }

        [TestMethod()]
        public void SetterTest()
        {
            ModuleResponse m1 = new ModuleResponse("m1", new decimal(44.00));
            m1.Name = "Test";
            m1.Score = new decimal(33.0);
            m1.SubModules = new List<ModuleResponse>
            {
                new ModuleResponse("k", new decimal(22.0))
            };

            Assert.AreEqual(m1.Name, "Test");
            Assert.AreEqual(m1.Score, new decimal(33.0));
            CollectionAssert.AreNotEquivalent(m1.SubModules, new List<ModuleResponse>());
        }

        [TestMethod()]
        public void AddAndRemoveSubModuleTest()
        {
            ModuleResponse parent = new ModuleResponse("parent", new decimal(22.0));
            Assert.AreEqual(parent.SubModules.Count, 0);

            ModuleResponse child = new ModuleResponse("child", new decimal(10.0));
            parent.AddSubModule(child);
            Assert.AreEqual(parent.SubModules.Count, 1);
            Assert.AreEqual(parent.SubModules[0], child);

            ModuleResponse child2 = new ModuleResponse("child2", new decimal(10.0));
            Assert.IsFalse(parent.RemoveSubModule(child2));
            Assert.AreEqual(parent.SubModules.Count, 1);
            Assert.IsTrue(parent.RemoveSubModule(child));
            Assert.AreEqual(parent.SubModules.Count, 0);
        }

        [TestMethod()]
        public void AddAndRemoveMultipleSubModuleTest()
        {
            ModuleResponse parent = new ModuleResponse("parent", new decimal(22.0));
            ModuleResponse child1 = new ModuleResponse("child1", new decimal(10.0));
            ModuleResponse child2 = new ModuleResponse("child2", new decimal(33.0));
            List<ModuleResponse> list = new()
            {
                child1, child2
            };

            Assert.AreEqual(parent.SubModules.Count, 0);
            parent.AddSubModulesList(list);
            Assert.AreEqual(parent.SubModules.Count, 2);
            Assert.IsTrue(parent.SubModules.Contains(child1));
            Assert.IsTrue(parent.SubModules.Contains(child2));

            list.Remove(child2);
            Assert.AreEqual(parent.RemoveSubModuleList(list), 1);
            Assert.IsFalse(parent.SubModules.Contains(child1));
            Assert.IsTrue(parent.SubModules.Contains(child2));
            Assert.AreEqual(parent.SubModules.Count, 1);

            parent.AddSubModule(child1);
            ModuleResponse child3 = new ModuleResponse("child3", new decimal(100.0));
            list.Add(child2);
            list.Add(child3);
            Assert.AreEqual(parent.RemoveSubModuleList(list), 2);
            Assert.IsFalse(parent.SubModules.Contains(child1));
            Assert.IsFalse(parent.SubModules.Contains(child2));
            Assert.IsFalse(parent.SubModules.Contains(child3));
            Assert.AreEqual(parent.SubModules.Count, 0);
        }

        [TestMethod]
        public void ToStringTest()
        {

            ModuleResponse m1 = new ModuleResponse("child1", new decimal(10.0));
            ModuleResponse m2 = new ModuleResponse("child2", new decimal(33.0));
            List<ModuleResponse> list = new List<ModuleResponse>()
            {
                m1, m2
            };

            ModuleResponse parent = new ModuleResponse("parent", new decimal(22.0), list);

            String result = parent.ToString();

            Assert.IsTrue(result.Contains(m1.ToString()));
            Assert.IsTrue(result.Contains(m2.ToString()));
        }

    }
}