using TorchSharp;
using webapi.Data;
using static TorchSharp.torch;
using webapi.DocumentModule.Abstract.TorchSharp;
using webapi.FeatureExtractors;

namespace webapi.DocumentModule.Implementations.TorchSharp
{
    public class DummyTorchSharpModule : AbstractTorchSharpModule
    {
        public override string Name { get; } = "DummyTorchSharpModule";

        public DummyTorchSharpModule() : base()
        {
        }

        public override ModuleResponse Evaluate(DocumentParser parser)
        {
            return new ModuleResponse("ML-model", new decimal(70.0));
        }

        public override void Train()
        {
            return;
        }

        public override nn.Module<Tensor, Tensor> GetModel()
        {
            return null;
        }

    }
}
