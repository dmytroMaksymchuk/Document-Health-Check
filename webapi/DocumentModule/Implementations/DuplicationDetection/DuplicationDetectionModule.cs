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
    private const string EvaluateScriptPath = "./DocumentModule/Implementations/DuplicationDetection/PythonModel/spacy_evaluate.py";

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

        if (n < 2)
        {
            return new ModuleResponse(this.Name, new decimal(100), null, "Too few paragraphs to detect duplication");
        }

        var forFeedback = new List<(float Similarity, string Paragraph1, string Paragraph2)>();

        using PythonProcess process = PythonProcess.createProcess(EvaluateScriptPath);
        process.Start();
        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                var par1 = paragraphs.ElementAt(i);
                var par2 = paragraphs.ElementAt(j);

                float similarity = process.Interact<SimilarityDTO>(par1, par2).similarity;
                score += similarity;
                if (similarity > 0.5) forFeedback.Add((similarity, par1, par2));
            }
        }

        var averageScore = score / (n * (n - 1) / 2);
        double mapScore = (1 - Math.Pow((averageScore + 1) / 2, Math.E)) * 100;
        
        return new ModuleResponse(this.Name, new decimal(mapScore), null, ConstructFeedback(forFeedback));
    }

    private string ConstructFeedback(List<(float Similarity, string Paragraph1, string Paragraph2)> forFeedback)
    {
        var sortedForFeedback = forFeedback.OrderByDescending(x => x.Similarity)
            .Select(x => new
            {
                Similarity = x.Similarity,
                Paragraph1 = x.Paragraph1,
                Paragraph2 = x.Paragraph2
            }).Take(5)
            .ToList();
        try
        {
            return FeedbackConstructor.HandlebarsCompile(FeedbackConstructor.feedbackDuplication, sortedForFeedback);
        } catch (Exception e)
        {
            return "Error while constructing feedback. \n";
        }
    }
    
    /// <summary>
    /// Trains the machine learning model for a specified dataset
    /// </summary>
    public void Train()
    {
        using PythonProcess process = PythonProcess.createProcess("./DocumentModule/Implementations/DuplicationDetection/PythonModel/train.py");
        process.Start().Wait();
    }
}
