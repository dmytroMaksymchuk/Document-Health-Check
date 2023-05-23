using TorchSharp;
using webapi.Data.DTO;
using webapi.FeatureExtractors;
using static TorchSharp.torch;

namespace webapi.DocumentModule.Abstract.TorchSharp
{
    public abstract class AbstractTorchSharpModule : IModule
    {
        public abstract string Name { get; }
        public abstract string ModelPath { get; }
        protected nn.Module<Tensor, Tensor> _model { get; set; }

        protected AbstractTorchSharpModule()
        {
            try
            {
                _model = Load();
            } catch
            {
                _model = GetModel();
            }
        }

        public abstract ModuleResponse Evaluate(DocumentParser parser);

        public abstract void Train();

        public nn.Module<Tensor, Tensor> Load()
        {
            return (nn.Module<Tensor, Tensor>)GetModel().load(ModelPath);
        }

        public void Save()
        {
            _model.save(ModelPath);
        }

        /*
         * Define your pytorch module here
         */
        public abstract nn.Module<Tensor, Tensor> GetModel();
    }
}
