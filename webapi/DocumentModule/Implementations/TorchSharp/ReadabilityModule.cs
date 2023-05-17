using TorchSharp;
using webapi.Data;
using webapi.DocumentModule.Abstract.TorchSharp;
using webapi.FeatureExtractors;
using static TorchSharp.torch;

namespace webapi.DocumentModule.Implementations.TorchSharp
{
    public class ReadabilityModule : AbstractTorchSharpModule
    {
        public override string Name => "Readability";

        public override ModuleResponse Evaluate(DocumentParser parser)
        {
            foreach (var par in parser.getListOfParagraphs())
            {
                
            }
        }

        public override torch.nn.Module<torch.Tensor, torch.Tensor> GetModel()
        {
            
        }

        public override void Train()
        {
            throw new NotImplementedException();
        }

        public class ReadabilityModel : nn.Module<Tensor, Tensor>
        {
            private nn.Module<Tensor, Tensor> lin1 = nn.Linear(6, 10);
            private nn.Module<Tensor, Tensor> lin2 = nn.Linear(10, 10);
            private nn.Module<Tensor, Tensor> lin3 = nn.Linear(10, 1);
            
            public ReadabilityModel() :base(nameof(ReadabilityModel)) 
            {
                RegisterComponents();
            }

            public override Tensor forward(Tensor input)
            {
                var output1 = nn.functional.relu(lin1.forward(input));
                var output2 = lin2.forward(output1);
                var output3 = nn.functional.Sigmoid(lin3.forward(output2));
                return output3;
            }
        }
    }

    
}
