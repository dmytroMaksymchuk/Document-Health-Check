using Newtonsoft.Json;
using webapi.Data.DTO;
using webapi.DocumentModule.Implementations.Consistency;
using webapi.Services;
using static TorchSharp.torch;
using static TorchSharp.torch.nn;

namespace webapi.DocumentModule.Implementations.DuplicationDetectionModule
{
    public class DuplicationDetectionModule : IModule
    {
        private Dictionary<string, int> vocab;
        private PythonScriptService scriptService;
        private Tensor batchX;
        private Tensor batchY;
       
        public string Name { get; } = "Duplication Detection";

        public DuplicationDetectionModule() : base() {
            this.vocab = new Dictionary<string, int>();
            this.scriptService = new PythonScriptService();
        }

        public ModuleResponse Evaluate(DocumentParser parser)
        {
            var paragraphs = parser.GetParagraphs();
            string path = "./DocumentModule/Implementations/DuplicationDetection/PythonModel/evaluate.py";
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

            var averageScore = score / (n * (n - 1) / 2);
            double mapScore = (1 - Math.Pow((averageScore + 1) / 2, Math.E)) * 100;

            return new ModuleResponse("Duplication Detection", new decimal(mapScore));
        }

        public  void Train()
        {
            scriptService.InvokePythonScript("./DocumentModule/Implementations/DuplicationDetection/PythonModel/train.py");

            Console.WriteLine("Trained Word2vec");
        }
    }
}
