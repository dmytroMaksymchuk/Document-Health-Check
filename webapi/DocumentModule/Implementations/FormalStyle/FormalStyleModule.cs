using java.lang;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TorchSharp.Modules;
using webapi.Data.DTO;
using webapi.DocumentModule.Abstract.TorchSharp;
using webapi.DocumentModule.Implementations.FormalStyle.PythonModel;
using webapi.Services;
using static TorchSharp.torch;
using static TorchSharp.torch.nn;
using Double = System.Double;
using Exception = System.Exception;

namespace webapi.DocumentModule.Implementations.FormalStyle
{
    public class FormalStyleModule : AbstractTorchSharpModule
    {
        private PythonScriptService scriptService;
        public override string Name { get; } = "FormalStyle";
        public override string ModelPath { get; }

        public FormalStyleModule() : base() {
            this.scriptService = new PythonScriptService();
        }

        public override ModuleResponse Evaluate(DocumentParser parser)
        {
            float score = 0.0f;
            var paragraphs = parser.GetParagraphs();
            string path = "./DocumentModule/Implementations/FormalStyle/PythonModel/formalize.py";
            if (!Directory.Exists(path))
            {
                var a = 5;
            }
            
            if(!paragraphs.Any())
            {
                return new ModuleResponse("formal style", new decimal(0.0));
            }
            
            for (int i = 0; i < paragraphs.Count(); i++)
            {
                var par1 = paragraphs.ElementAt(i);

                try
                {
                    scriptService.InvokePythonScript(path, par1);
                    score += scriptService.GetFromOutput<Score>().score;
                } catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
                
            }
            var finalScore = (score / paragraphs.Count()) * 10;
            return new ModuleResponse("formal style", new decimal(finalScore));
        }

        public override void Train()
        {
            // Fine tuning could be done here
        }


        public override Module<Tensor, Tensor> GetModel()
        {
            return null;
        }
    }
}
