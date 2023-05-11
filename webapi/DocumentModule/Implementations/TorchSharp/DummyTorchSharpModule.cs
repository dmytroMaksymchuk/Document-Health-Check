using TorchSharp;
using static TorchSharp.torch;
using webapi.DocumentModule.Abstract.TorchSharp;
namespace webapi.DocumentModule.Implementations.TorchSharp
{
    public class DummyTorchSharpModule : AbstractTorchSharpModule
    {
        public DummyTorchSharpModule() : base()
        {
        }

        public override ModuleResponse Evaluate(DocObj doc)
        {
            throw new NotImplementedException();
        }

        public override void Train()
        {
            throw new NotImplementedException();
        }

        public override nn.Module<Tensor, Tensor> GetModel()
        {
            return null;
        }
    }
}
