using webapi.Attributes;
using webapi.Data.DTO;
using webapi.DocumentParsers;
using webapi.Services;

namespace webapi.DocumentModule.Implementations.DuplicationDetection;

/// <summary>
/// Module to evaluate a document on how much duplication is present in
/// the written text.
/// Duplication may mean that it is an exact copy, but duplication might
/// also be semantic duplication where the pieces of text are not exactly
/// the same, but describe the same concept or subject that was already
/// written about earlier. The more duplication is found, the worse the
/// score gets.
/// </summary>
[DocumentModule]
public class DuplicationDetectionModule : IModule
{

    /// <summary>
    /// The service that handles running python scripts
    /// </summary>
    private readonly PythonScriptService _scriptService;

    /// <summary>
    /// Path to the python script for evaluating the document on the duplication criteria
    /// </summary>
    private const string EvaluateScriptPath = "./DocumentModule/Implementations/DuplicationDetection/PythonModel/evaluate.py";

    /// <summary>
    /// Path to the python script for training the machine learning model
    /// </summary>
    private const string TrainScriptPath = "./DocumentModule/Implementations/DuplicationDetection/PythonModel/train.py";

    /// <inheritdoc />
    public string Name { get; } = "Duplication Detection";

    /// <inheritdoc />
    public List<string> AcceptedDocumentTypes { get; } = new() {"ALL"};

    /// <summary>
    /// Constructor for the duplication module
    /// </summary>
    public DuplicationDetectionModule() : base() {
        this._scriptService = new PythonScriptService();
    }

    /// <summary>
    /// Evaluates the given document on the duplication criteria
    /// </summary>
    /// <param name="parser">The parser that hold the to be evaluated document</param>
    /// <returns>A moduleResponse indicating how much duplication is present in the document</returns>
    public ModuleResponse Evaluate(DocumentParser parser)
    {
        var paragraphs = parser.GetParagraphs();
        double score = 0.0;
        int n = paragraphs.Count();

        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                var par1 = paragraphs.ElementAt(i);
                var par2 = paragraphs.ElementAt(j);

                _scriptService.InvokePythonScript(EvaluateScriptPath, par1, par2);

                score += _scriptService.GetFromOutput<SimilarityDTO>().similarity;
                Console.WriteLine(score);
            }
        }

        var averageScore = score / (n * (n - 1) / 2);
        double mapScore = (1 - Math.Pow((averageScore + 1) / 2, Math.E)) * 100;

        return new ModuleResponse(this.Name, new decimal(mapScore));
    }

    /// <summary>
    /// Trains the machine learning model for a specified dataset
    /// </summary>
    public void Train()
    {
        _scriptService.InvokePythonScript(TrainScriptPath);

        Console.WriteLine("Trained Word2vec");
    }
}
