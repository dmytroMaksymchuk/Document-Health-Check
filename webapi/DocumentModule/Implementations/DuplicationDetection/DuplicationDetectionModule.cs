using Newtonsoft.Json;
using webapi.Data.DTO;
using webapi.DocumentParsers;
using webapi.Python;
using static TorchSharp.torch;
using static TorchSharp.torch.nn;

namespace webapi.DocumentModule.Implementations.DuplicationDetection;

public class DuplicationDetectionModule : IModule
{
    private Dictionary<string, int> vocab;
        private Tensor batchX;
        private Tensor batchY;

    public string Name { get; } = "Duplication Detection";
    
    public ModuleResponse Evaluate(DocumentParser parser)
    {
        var paragraphs = parser.GetParagraphs();
        string path = "./DocumentModule/Implementations/DuplicationDetection/PythonModel/evaluate.py";
        double score = 0.0;
        int n = paragraphs.Count();

        using PythonProcess process = PythonProcess.createProcess(path);
        process.Start();
        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                var par1 = paragraphs.ElementAt(i);
                var par2 = paragraphs.ElementAt(j);

                score += process.Interact<SimilarityDTO>(par1, par2).similarity;

                //Console.WriteLine(score);
            }
        }

        var averageScore = score / (n * (n - 1) / 2);
        double mapScore = (1 - Math.Pow((averageScore + 1) / 2, Math.E)) * 100;

        return new ModuleResponse(this.Name, new decimal(mapScore));
    }

    public void Train()
    {
        using PythonProcess process = PythonProcess.createProcess("./DocumentModule/Implementations/DuplicationDetection/PythonModel/train.py");
        process.Start().Wait();
        
        //Console.WriteLine("Trained Word2vec");
    }
}
