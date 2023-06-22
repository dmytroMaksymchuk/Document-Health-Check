using System.Globalization;
using ikvm.extensions;
using webapi.Attributes;
using webapi.Data.DTO;
using webapi.DocumentModule.Implementations.DuplicationDetection;
using webapi.DocumentParsers;
using webapi.Python;

namespace webapi.DocumentModule.Implementations.Completeness;

/// <summary>
/// 
/// </summary>
[DocumentModule]
public class CompletenessModule : IModule
{
    /// <inheritdoc />
    public string Name => "Completeness";

    public List<string> AcceptedDocumentTypes => new() { "ALL" };
    private PythonProcessFactory _processFactory;
    public IConfiguration documentProperties;
    public readonly string duplicationScriptPath = "./DocumentModule/Implementations/DuplicationDetection/PythonModel/sentence_transformer.py";

    /// <summary>
    /// 
    /// </summary>
    /// <param name="processFactory"></param>
    /// <param name="configurationBuilder"></param>
    public CompletenessModule(PythonProcessFactory processFactory, ConfigurationBuilder configurationBuilder)
    {

        this._processFactory = processFactory;
        this.documentProperties = configurationBuilder
            .AddJsonFile("./Data/documentproperties.json", optional: true, reloadOnChange: true)
            .Build();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="doc"></param>
    /// <returns></returns>
    public ModuleResponse Evaluate(DocumentParser doc)
    {
        var headingResponse = EvaluateHeadings(doc);
        var metadataResponse = EvaluateMetaData(doc);
        decimal avg = headingResponse.Score * 0.75m + metadataResponse.Score * 0.25m;


        var response = new ModuleResponse(Name, avg);
        response.AddSubModule(headingResponse);
        response.AddSubModule(metadataResponse);

        return response;
    }
        
    public ModuleResponse EvaluateHeadings(DocumentParser doc)
    {
        const float similarity_threshold = 0.8f;

        string[]? expectedHeadings = documentProperties.GetSection(doc.DocumentType).Get<string[]>();
        if (expectedHeadings == null)
            return new ModuleResponse("Headings", 0, FeedbackConstructor.HandlebarsCompile(FeedbackConstructor.errorHeadingMatching, ""));

        string[] foundHeadings = doc.GetHeadingsWithLevel(1).Concat(doc.GetHeadingsWithLevel(2)).ToArray();

        List<string> forFeedback = new List<string>();
        float score = 0;

        using PythonProcess process = _processFactory.Build(duplicationScriptPath);
        process.Start();
        foreach (String expectedHeading in expectedHeadings)
        {
            float max_similarity = -1;
            foreach (string heading in foundHeadings)
            {
                SimilarityDTO d = process.Interact<SimilarityDTO>(expectedHeading, heading);

                max_similarity = Math.Max(max_similarity, d.similarity);
            }

            if (max_similarity >= similarity_threshold)
                score++;
            else
                forFeedback.Add(expectedHeading);

        }

        score /= expectedHeadings.Length;
        string feedback = FeedbackConstructor.HandlebarsCompile(FeedbackConstructor.feedbackHeadingMatching, forFeedback);

        return new ModuleResponse("Headings", new decimal(score*100), feedback);
    }

    public ModuleResponse EvaluateMetaData(DocumentParser doc)
    {
        var metaData = doc.GetTitlePageMetaData();
        var documentHistory = doc.GetDocumentHistoryTable();
        List<string> feedbackRemarks = new List<string>();
        double score = 0;
         
        if (metaData!= null && metaData.ElementAt(0).StartsWith("Version:") && metaData.ElementAt(1).StartsWith("Status:") &&
            metaData.ElementAt(2).StartsWith("Approver:") && metaData.ElementAt(3).StartsWith("Author:")) 
            score += 10;
        else {
            feedbackRemarks.Add("Title page data is not in the correct format. \n Should be: Version: x.x, Status: x, Approver: x, Author: x \n");
        }

        score += CheckDocumentHistory(documentHistory, ref feedbackRemarks);
        var latestVersion = GetLastVersionFromHistory(documentHistory);
        if (metaData == null)
        {
            metaData = new List<string>();
        }

        foreach (var data in metaData)
        {
            if (data.StartsWith("Version:"))
            {
                score += CheckVersion(data, latestVersion, ref feedbackRemarks);
            }
            else if (data.StartsWith("Status:"))
            {
                var status = data[7..];
                if (status.isEmpty())
                {
                    feedbackRemarks.Add("Status is not set. \n");
                    continue;
                }
                score += 5;

                switch ((status, latestVersion))
                {
                    case (_, >= 1.0) when status.Contains("Final") || status.Contains("Approved"):
                        score += 15;
                        break;
                    case (_, < 1.0) when status.Contains("Draft"):
                        score += 15;
                        break;
                    case (_, _) when status.Contains("Draft") && ( (int)latestVersion != latestVersion ):
                        score += 15;
                        break;
                    default:
                        feedbackRemarks.Add("Version and Status don't match on the title page\n");
                        break;
                } 
            }
            else if (data.StartsWith("Approver:"))
            {
                var approver = data[9..];
                if (!approver.isEmpty()) score += 10;
                else feedbackRemarks.Add("Approver is not set. \n");
            }
            else if (data.StartsWith("Author:"))
            {
                var author = data[7..];
                if (!author.isEmpty()) score += 10;
                else feedbackRemarks.Add("Author is not set. \n");
            }
        }

        string feedback = FeedbackConstructor.HandlebarsCompile(FeedbackConstructor.feedbackMetaData, feedbackRemarks);
        return new ModuleResponse("MetaData", new decimal(score), feedback); 
    }

    public double CheckVersion(string data, double latestVersion, ref List<string> feedback)
    {
        double score = 0;
        var version = data[8..];
        if (version.isEmpty())
        {
            feedback.Add("Version is not set. \n");
            return score;
        }
        score += 5;

        double versionNumber;
        try
        {
            versionNumber = ParseVersion(version);
        }
        catch (Exception e)
        {
            feedback.Add("Version is not a number. \n");
            return score;
        }

            
        if (versionNumber == latestVersion) score += 15;
        else
        {
            feedback.Add("Version does not match the latest version in document history. \n");
        }

        return score;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="table"></param>
    /// <param name="feedback"></param>
    /// <returns></returns>
    public double CheckDocumentHistory(List<IEnumerable<string>> table, ref List<string> feedback)
    {
        double score = 0;
        if(table == null || table.Count == 0) return score;
            
        if(table[0].ElementAt(0).StartsWith("Vers") && table[0].ElementAt(1).StartsWith("Date") &&
            table[0].ElementAt(2).StartsWith("Author") && table[0].ElementAt(3).StartsWith("Status") &&
            table[0].ElementAt(4).StartsWith("Comment")) score += 15;
        else {
            feedback.Add("Document history table is not in the correct format. \n Should be: Version, Date, Author, Status, Comment \n");
        }

        bool hasIssue = false;
        for (int i = 1; i < table.Count; i++)
        {
            if (table[i].ElementAt(4) == null)
            {
                feedback.Add("Comment is not set in line" + i + "\n");
                hasIssue = true;
            }

            string status = table[i].ElementAt(3).ToLower().Trim();
            double version = ParseVersion(table[i].ElementAt(0));

            switch ((status, version))
            {
                case ("draft", < 1.0):  
                    break;
                case ("draft", _) when (int)version != version: //it is allowed to be draft if the version is not an integer (e.g. 1.0, 2.0)
                    break;
                case ("reviewed", >= 1.0):
                    break;
                case ("completed", >= 1.0):
                    break;
                case ("approved", >= 1.0):
                    break;
                case ("concept", _):
                    feedback.Add($"Use draft instead of concept in line {i}. \n");
                    hasIssue = true;
                    break;
                case ("final", _):
                    feedback.Add($"Use approved instead of final in line {i}. \n");
                    hasIssue = true;
                    break;
                case (_, _):
                    feedback.Add($"Status doesn't match version number in line {i}. \n");
                    hasIssue = true;
                    break;
            };
        }

        if (!hasIssue)
            score += 15;
        return score;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="table"></param>
    /// <returns></returns>
    public double GetLastVersionFromHistory(List<IEnumerable<string>> table)
    {
        if (table == null || table.Count == 0) return -1;
        for (var i = table.Count - 1; i > 0; i--)
        {
            var lastVersion = table[i].ElementAt(0);
            if (lastVersion == null || table[i].ElementAt(3) == null) continue;

            double lastVersionNum = -1;
            try
            {
                lastVersionNum = ParseVersion(lastVersion);
            }
            catch (Exception e) {}

            return lastVersionNum;
        }

        return -1;
    }

    private double ParseVersion(string s)
    {
        s = s.Replace(",", ".");
        return Convert.ToDouble(s, new CultureInfo("en-US"));
    }

    /// <summary>
    /// 
    /// </summary>
    public void Train()
    {
    }

}
