using TorchSharp;
using static TorchSharp.torch;

namespace webapi.DocumentModule.Abstract.TorchSharp
{
    public abstract class AbstractTorchSharpModule : IModule
    {
        public AbstractTorchSharpModule()
        {
            _model = GetModel();
        }

        public abstract ModuleResponse Evaluate(DocObj doc);

        public abstract void Train();

        public nn.Module<Tensor, Tensor> Load(string modelPath)
        {
            return (nn.Module<Tensor, Tensor>)GetModel().load(modelPath);
        }

        /*
         * Define your pytorch module here
         */
        public abstract nn.Module<Tensor, Tensor> GetModel();

        private nn.Module<Tensor, Tensor> _model { get; }
    }
}
