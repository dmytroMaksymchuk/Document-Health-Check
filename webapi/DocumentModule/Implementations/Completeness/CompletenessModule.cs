using DocumentFormat.OpenXml.Office2021.Drawing.Livefeed;
using System.Linq;
using java.awt;
using Microsoft.Identity.Json.Schema;
using Microsoft.Identity.Json.Utilities;
using webapi.Data.DTO;
using webapi.DocumentModule.Implementations.DuplicationDetection;
using webapi.DocumentModule.Implementations.FormalStyle.PythonModel;
using webapi.DocumentParsers;
using webapi.Python;

namespace webapi.DocumentModule.Implementations.Completeness
{
    public class CompletenessModule : IModule
    {
        public string Name => "Completeness";
        public string duplicationScriptPath => "./DocumentModule/Implementations/DuplicationDetection/PythonModel/evaluate.py";
        public float similarity_threshold = 0.4f;

        public ModuleResponse Evaluate(DocumentParser doc)
        {
            // String[] expectedHeadings = new String[] { "Architectural aims and framework", "Architectural model", "Use case view", "Logical view",
            // "Process view", "Implementation view", "Deployment view", "Data view", "Security view", "3rd Party Components"};
            //
            // IEnumerable<String> headings = doc.GetHeadingsWithLevel(0).Concat(doc.GetHeadingsWithLevel(1)); 
            // List<string> forFeedback = new List<string>();
            // float score = 0;
            //
            // using PythonProcess process = PythonProcess.createProcess(duplicationScriptPath);
            // process.Start();
            // foreach (String expectedHeading in expectedHeadings)
            // {
            //     float max_similarity = -1;
            //     foreach (string heading in headings)
            //     {
            //         SimilarityDTO d = process.Interact<SimilarityDTO>(expectedHeading, heading);
            //                
            //         max_similarity = Math.Max(max_similarity, d.similarity);
            //     }
            //
            //     if (max_similarity >= similarity_threshold)
            //         score ++;
            //     else
            //         forFeedback.Add(expectedHeading);
            //
            // }
            //
            // score /= expectedHeadings.Length;
            //
            // foreach (string feedback in forFeedback)
            // {
            //     Console.WriteLine(feedback);
            // }
            var moduleResponse = EvaluateMetaData(doc);
            var subModuleResponses = new List<ModuleResponse>();
            subModuleResponses.Add(moduleResponse);
            return new ModuleResponse("Completeness", new decimal(2), subModuleResponses);
        }
        
        private ModuleResponse EvaluateMetaData(DocumentParser doc)
        {
            var metaData = doc.GetTitlePageMetaData();
            var documentHistory = doc.GetDocumentHistoryTable();
            double score = 0;
            
            if(metaData.ElementAt(0).StartsWith("Version:") && metaData.ElementAt(1).StartsWith("Status:") &&
               metaData.ElementAt(2).StartsWith("Approver:") && metaData.ElementAt(3).StartsWith("Author:")) 
                score += 10;
            else {
                //TODO Feedback
            }

            score += CheckDocumentHistory(documentHistory);
            var latestVersion = GetLastVersionFromHistory(documentHistory);

            foreach (var data in metaData)
            {
                if (data.StartsWith("Version:"))
                {
                    score += CheckVersion(data, latestVersion);

                }
                else if (data.StartsWith("Status:"))
                {
                    var status = data[7..];
                    if (status == null)
                    {
                        //TODO feedback
                        continue;
                    }
                    score += 5;

                    if (status == "Final") score += 15;
                    //TODO check if status 
                }
                else if (data.StartsWith("Approver:"))
                {
                    var approver = data[9..];
                    if (approver != null) score += 10;
                    else //TODO feedback
                        continue;
                }
                else if (data.StartsWith("Author"))
                {
                    var author = data[7..];
                    if (author != null) score += 10;
                    else //TODO feedback
                        continue;
                }
            }
            
            return new ModuleResponse("MetaData", new decimal(score)); 
        }

        private double CheckVersion(string data, double latestVersion)
        {
            double score = 0;
            var version = data[8..];
            if (version == null)
            {
                //TODO feedback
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
                versionNumber = -1;
                //TODO feedback
            }

            if (versionNumber >= 1) score += 5;
            else
            {
                //TODO feedback
            }
            if (versionNumber == latestVersion) score += 10;
            else
            {
                //TODO feedback
            }

            return score;
        }

        private double CheckDocumentHistory(List<IEnumerable<string>> table)
        {
            double score = 0;
            if(table == null || table.Count == 0) return score;
            
            if(table[0].ElementAt(0).StartsWith("Vers") && table[0].ElementAt(1).StartsWith("Date") &&
               table[0].ElementAt(2).StartsWith("Author") && table[0].ElementAt(3).StartsWith("Status") &&
               table[0].ElementAt(4).StartsWith("Comment")) score += 15;
            else {
                //TODO Feedback
            }

            for (int i = 1; i < table.Count; i++)
            {
                if (table[i].ElementAt(4) == null)
                {
                    //TODO feedback
                    return score;
                }

                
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
