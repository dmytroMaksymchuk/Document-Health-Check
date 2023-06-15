using System.Runtime.CompilerServices;
using Moq;
using static TorchSharp.torch;
using webapi.Services;

namespace webapiTests.Services;

[TestClass()]
public class ModelLoaderTests
{
    [TestMethod()]
    public void ModelLoaderTest()
    {
        ModelLoader loader = new ModelLoader();

        Assert.IsNotNull(loader);
    }

    [TestMethod()]
    public void LoadModuleTest()
    {
        ModelLoader loader = new ModelLoader();
        Mock<TestTensorModule> module = new Mock<TestTensorModule>("name");
        string modelPath = "79";
        module.Setup(x => x.load(modelPath, true, null)).Returns(module.Object);

        Assert.AreEqual(module.Object, loader.LoadModule(module.Object, modelPath));
    }

    public class TestTensorModule : nn.Module<Tensor, Tensor>
    {
        protected TestTensorModule(string name) : base(name)
        {
        }

        protected TestTensorModule(IntPtr handle, IntPtr boxedHandle) : base(handle, boxedHandle)
        {
        }

        public override Tensor forward(Tensor input)
        {
            return null;
        }
    }
}