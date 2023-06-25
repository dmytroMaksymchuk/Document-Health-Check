using webapi.DocumentModule.Implementations.Readability;
using static TorchSharp.torch;

namespace webapiTests.DocumentModule.Implementations.Readability;

[TestClass()]
public class ReadabilityModelTests
{
    [TestMethod()]
    public void ReadabilityModelTest()
    {
        ReadabilityModel model = new ReadabilityModel();
        Tensor input = tensor(new float[] { 0.1f, 0.2f, 0.3f , 0.4f, 0.5f, 0.6f}, requires_grad: true);
        
        Assert.IsNotNull(model);
        Assert.IsNotNull(input);

        Tensor output = model.forward(input);
        Assert.AreEqual(10, output.NumberOfElements);
    }
}