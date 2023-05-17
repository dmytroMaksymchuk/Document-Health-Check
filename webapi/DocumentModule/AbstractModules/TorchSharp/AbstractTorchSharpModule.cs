using TorchSharp;
using webapi.Data;
using webapi.FeatureExtractors;
using static TorchSharp.torch;

namespace webapi.DocumentModule.Abstract.TorchSharp
{
    public abstract class AbstractTorchSharpModule : IModule
    {
        public abstract string Name { get; }
        protected nn.Module<Tensor, Tensor> _model { get; }

        protected AbstractTorchSharpModule()
        {
            _model = GetModel();
        }

        public abstract ModuleResponse Evaluate(DocumentParser parser, FeatureExtractorService ft);

        public abstract void Train();

        public nn.Module<Tensor, Tensor> Load(string modelPath)
        {
            return (nn.Module<Tensor, Tensor>)GetModel().load(modelPath);
        }

        /*
         * Define your pytorch module here
         */
        public abstract nn.Module<Tensor, Tensor> GetModel();
    }
}
