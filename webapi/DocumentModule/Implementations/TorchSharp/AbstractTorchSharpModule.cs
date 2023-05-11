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

        public abstract nn.Module<Tensor, Tensor> load(string modelPath);

        public nn.Module<Tensor, Tensor> _model { get; }
    }
}
