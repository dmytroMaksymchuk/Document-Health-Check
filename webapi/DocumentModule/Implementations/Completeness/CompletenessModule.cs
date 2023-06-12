using DocumentFormat.OpenXml.Office2021.Drawing.Livefeed;
using System.Linq;
using System.Text.Encodings.Web;
using ikvm.extensions;
using java.awt;
using Microsoft.AspNetCore.Html;
using Microsoft.Identity.Json.Schema;
using Microsoft.Identity.Json.Utilities;
using Microsoft.IdentityModel.Tokens;
using webapi.Data.DTO;
using webapi.DocumentModule.Implementations.DuplicationDetection;
using webapi.DocumentModule.Implementations.FormalStyle.PythonModel;
using webapi.DocumentParsers;
using webapi.Python;
using HandlebarsDotNet;
using webapi.Attributes;

namespace webapi.DocumentModule.Implementations.Completeness
{
    [DocumentModule]
    public class CompletenessModule : IModule
    {
        public string Name => "Completeness";

        public List<string> AcceptedDocumentTypes => new() { "ALL" };

        public IConfiguration documentProperties;
        public readonly string duplicationScriptPath = "./DocumentModule/Implementations/DuplicationDetection/PythonModel/evaluate.py";
        public readonly float similarity_threshold = 0.4f;

        public CompletenessModule()
        {
            this.documentProperties = new ConfigurationBuilder()
            .AddJsonFile("./Data/documentproperties.json", optional: true, reloadOnChange: true)
            .Build();
        }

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
        
        private ModuleResponse EvaluateHeadings(DocumentParser doc)
        {
            string[] expectedHeadings = documentProperties.GetSection("O500").Get<string[]>();
            string[] foundHeadings = doc.GetHeadingsWithLevel(0).Concat(doc.GetHeadingsWithLevel(1)).ToArray();

            List<string> forFeedback = new List<string>();
            float score = 0;

            using PythonProcess process = PythonProcess.createProcess(duplicationScriptPath);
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

            FeedbackConstructor feedbackConstructor = new FeedbackConstructor();
            string feedback = "";
            try
            {
                feedback = feedbackConstructor.ConstructFeedbackHeadingMatching(forFeedback);
            }
            catch (Exception e)
            {
                feedback = "Error while constructing feedback: \n";
            }
            feedback = feedback.Replace(System.Environment.NewLine, string.Empty);

            return new ModuleResponse("Headings", new decimal(score*100), null, feedback);
        }

        private ModuleResponse EvaluateMetaData(DocumentParser doc)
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

                    switch (status)
                    {
                        case "Final":
                            score += 15;
                            break;
                        case "Draft":
                            score += 5;
                            break;
                        default:
                            feedbackRemarks.Add("Status is not set to Final or Draft. \n");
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

            var feedbackConstructor = new FeedbackConstructor();
            string feedback = "";
            try
            {
                feedback = feedbackConstructor.ConstructFeedbackMetaData(feedbackRemarks);
            }
            catch (Exception e)
            {
                feedback = "Error while constructing feedback. \n";
            }
            feedback = feedback.Replace(System.Environment.NewLine, string.Empty);

            return new ModuleResponse("MetaData", new decimal(score), null, feedback); 
        }

        private double CheckVersion(string data, double latestVersion, ref List<string> feedback)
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
                version = version.Replace(".", ",");
                versionNumber = Convert.ToDouble(version);
            }
            catch (Exception e)
            {
                feedback.Add("Version is not a number. \n");
                return score;
            }

            if (versionNumber >= 1) score += 5;
            else
            {
               feedback.Add("Version is not greater than 1. \n");
            }
            if (versionNumber == latestVersion) score += 10;
            else
            {
                feedback.Add("Version does not match the latest version in document history. \n");
            }

            return score;
        }

        private double CheckDocumentHistory(List<IEnumerable<string>> table, ref List<string> feedback)
        {
            double score = 0;
            if(table == null || table.Count == 0) return score;
            
            if(table[0].ElementAt(0).StartsWith("Vers") && table[0].ElementAt(1).StartsWith("Date") &&
               table[0].ElementAt(2).StartsWith("Author") && table[0].ElementAt(3).StartsWith("Status") &&
               table[0].ElementAt(4).StartsWith("Comment")) score += 15;
            else {
                feedback.Add("Document history table is not in the correct format. \n Should be: Version, Date, Author, Status, Comment \n");
            }

            for (int i = 1; i < table.Count; i++)
            {
                if (table[i].ElementAt(4) != null) continue;
                feedback.Add("Comment is not set in line" + i + "\n");
                return score;
            }

            score += 15;
            return score;

        }
        private double GetLastVersionFromHistory(List<IEnumerable<string>> table)
        {
            if (table == null || table.Count == 0) return -1;
            for (var i = table.Count - 1; i > 0; i--)
            {
                var lastVersion = table[i].ElementAt(0);
                if (table[i].ElementAt(3) != "Completed" && table[i].ElementAt(3) != "Reviewed") continue;
                double lastVersionNum = -1;
                try
                {
                    lastVersion = lastVersion.Replace(".", ",");
                    lastVersionNum = Convert.ToDouble(lastVersion);
                }
                catch (Exception e) {}

                return lastVersionNum;
            }

            return -1;
        }

        public void Train()
        {
            throw new NotImplementedException();
        }
    }
}
