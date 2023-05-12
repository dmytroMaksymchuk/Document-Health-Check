using TorchSharp;
using static TorchSharp.torch;
using webapi.DocumentModule.Abstract.TorchSharp;
using webapi.FeatureExtractors;

namespace webapi.DocumentModule.Implementations.TorchSharp
{
    public class DummyTorchSharpModule : AbstractTorchSharpModule
    {
        public DummyTorchSharpModule() : base()
        {
        }

        public override ModuleResponse Evaluate(DocumentParser parser)
        {
            throw new NotImplementedException();
        }

        public override void Train()
        {
            Console.WriteLine("Training rlly hard!");
        }

        public override nn.Module<Tensor, Tensor> GetModel()
        {
            return null;
        }

        public override string GetName()
        {
            return "TorchSharpModule";
        }
    }
}
