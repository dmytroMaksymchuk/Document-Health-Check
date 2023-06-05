using Newtonsoft.Json;
using webapi.Data.DTO;
using webapi.DocumentModule.Implementations.Consistency;
using webapi.Services;
using static TorchSharp.torch;
using static TorchSharp.torch.nn;

namespace webapi.DocumentModule.Implementations.ConsistencyModule
{
    public class DuplicationDetectionModule : IModule
    {
        private Dictionary<string, int> vocab;
        private PythonScriptService scriptService;
        private Tensor batchX;
        private Tensor batchY;
       
        public string Name { get; } = "Consistency";

        public DuplicationDetectionModule() : base() {
            this.vocab = new Dictionary<string, int>();
            this.scriptService = new PythonScriptService();
        }

        public ModuleResponse Evaluate(DocumentParser parser)
        {
            var paragraphs = parser.GetParagraphs();
            string path = "./DocumentModule/Implementations/Consistency/PythonModel/evaluate.py";
            double score = 0.0;
            int n = paragraphs.Count();

            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    var par1 = paragraphs.ElementAt(i);
                    var par2 = paragraphs.ElementAt(j);

                    scriptService.InvokePythonScript(path, par1, par2);

                    score += scriptService.GetFromOutput<SimilarityDTO>().similarity;
                    Console.WriteLine(score);
                }
            }

            score = score / (n * (n - 1) / 2);

            return new ModuleResponse("consistency", new decimal(score));
        }

        public  void Train()
        {
            scriptService.InvokePythonScript("./DocumentModule/Implementations/Consistency/PythonModel/train.py");

            Console.WriteLine("Trained Word2vec");
        }
    }
}
