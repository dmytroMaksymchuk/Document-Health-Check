using DocumentFormat.OpenXml.Wordprocessing;

namespace webapi.DocumentModule.Implementations.FormalStyle.PythonModel;

/// <summary>
/// Data Object for the score of a singular paragraph
/// </summary>
public class ParagraphScore
{
    /// <summary>
    /// Score of the paragraph
    /// </summary>
    public float Score = 0.0f;

    /// <summary>
    /// The corrected version of the original paragraph
    /// </summary>
    public string CorrectedParagraph = "";
}
