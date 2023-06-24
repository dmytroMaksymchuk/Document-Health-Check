using webapi.Attributes;
using webapi.Data.DTO;
using webapi.DocumentModule.Implementations.FormalStyle.PythonModel;
using webapi.DocumentParsers;
using webapi.Python;

namespace webapi.DocumentModule.Implementations.FormalStyle;

/// <summary>
/// Module to evaluate a document on how formal the style of the written text is and
/// how consistent that style stays in the whole document.
/// The module does this by using a machine learning model that rewrites the document
/// in a formal style. The closer the rewritten document is to the original the higher
/// the final score will be. Conversely the more changes were made (deletions, added
/// words, changed sentence structures) the final lower the score becomes.
/// </summary>
[DocumentModule]
public class FormalStyleModule : IModule
{
    /// <inheritdoc />
    public string Name { get; } = "Formal Style";

    private const string EvaluateScriptPath = "./DocumentModule/Implementations/FormalStyle/PythonModel/formalize.py";
    private PythonProcessFactory _processFactory;
    /// <inheritdoc />
    public List<string> AcceptedDocumentTypes { get; } = new() {"ALL"};

    /// <summary>
    /// Constructor for the formalStyleModule
    /// </summary>
    public FormalStyleModule(PythonProcessFactory processFactory) : base()
    {
        this._processFactory = processFactory;
    }

    /// <summary>
    /// Evaluates the given document on how consistent and formal the written style is
    /// </summary>
    /// <param name="parser">The parser holding the document</param>
    /// <returns>A moduleResponse specifying the score of the the formal style of the
    /// given document</returns>
    public ModuleResponse Evaluate(DocumentParser parser)
    {
        float score = 0.0f;
        var paragraphs = parser.GetParagraphs();
        if(!paragraphs.Any())
        {
            return new ModuleResponse("formal style", new decimal(0.0));
        }
        
        var forFeedback = new List<(float, (string, string))>();

        using PythonProcess p = _processFactory.Build(EvaluateScriptPath);
        p.Start();
        for (int i = 0; i < paragraphs.Count(); i++)
        {
            var par1 = paragraphs.ElementAt(i);

            ParagraphScore s = p.Interact<ParagraphScore>(par1);
            if (s.Score < 6.0f)
            {
                forFeedback.Add((s.Score, (s.CorrectedParagraph, par1)));
            }
            score += s.Score;
        }

        var finalScore = (score / paragraphs.Count()) * 10;
        
        
        return new ModuleResponse(this.Name, new decimal(finalScore), null, ConstructFeedback(forFeedback));
    }

    /// <summary>
    /// Constructs the feedback after evaluation
    /// </summary>
    /// <param name="forFeedback">The feedback object to populate</param>
    /// <returns>The compiled feedback</returns>
    private string ConstructFeedback(List<(float, (string, string))> forFeedback)
    {
        var sortedForFeedback = from entry in forFeedback orderby entry.Item1 select entry;
        var paragraphFeedback = sortedForFeedback.Take(5)
            .ToDictionary(
                kvp => kvp.Item2.Item1,  
                kvp => kvp.Item2.Item2);
        try
        {
            return FeedbackConstructor.HandlebarsCompile(FeedbackConstructor.FeedbackFormalStyle, paragraphFeedback);
        } catch (Exception e)
        {
            return "Error while constructing feedback. \n";
        }
    }
    
    /// <summary>
    /// The used machine learning model for this module is not able to be trained
    /// at the moment.
    /// </summary>
    public void Train()
    {
        // Fine tuning could be done here if a custom machine learning model is used
    }
}
