using webapi.Attributes;
using webapi.Data.DTO;
using webapi.DocumentParsers;
using webapi.Python;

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
    /// Path to the python script for evaluating the document on the duplication criteria
    /// </summary>
    private const string EvaluateScriptPath = "./DocumentModule/Implementations/DuplicationDetection/PythonModel/evaluate.py";

    /// <summary>
    /// Path to the python script for training the machine learning model
    /// </summary>
    private const string TrainScriptPath = "./DocumentModule/Implementations/DuplicationDetection/PythonModel/train.py";

    private PythonProcessFactory _processFactory;
    
    /// <inheritdoc />
    public string Name { get; } = "DuplicationDetection";
    /// <inheritdoc />
    public List<string> AcceptedDocumentTypes { get; } = new() {"ALL"};

    /// <summary>
    /// Constructor for the duplication module
    /// </summary>
    public DuplicationDetectionModule(PythonProcessFactory processFactory) : base()
    {
        this._processFactory = processFactory;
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

        using PythonProcess process = _processFactory.build(EvaluateScriptPath);
        process.Start();
        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                var par1 = paragraphs.ElementAt(i);
                var par2 = paragraphs.ElementAt(j);

                score += process.Interact<SimilarityDTO>(par1, par2).similarity;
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
        using PythonProcess process = _processFactory.build("./DocumentModule/Implementations/DuplicationDetection/PythonModel/train.py");
        process.Start().Wait();
    }
}
