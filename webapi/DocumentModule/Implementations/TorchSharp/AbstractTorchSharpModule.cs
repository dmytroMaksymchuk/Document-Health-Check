using TorchSharp;
using static TorchSharp.torch;

namespace webapi.DocumentModule.Implementations.TorchSharp
{
    public abstract class AbstractTorchSharpModule : IModule
    {
        public AbstractTorchSharpModule(nn.Module<Tensor, Tensor> model) 
        {
            this._model = model;
        }

        public abstract ModuleResponse evaluate(DocObj doc);

        public abstract void train();

        public nn.Module<Tensor, Tensor> _model { get; }
    }
}
