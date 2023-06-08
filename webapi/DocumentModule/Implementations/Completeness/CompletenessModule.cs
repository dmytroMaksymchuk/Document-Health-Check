using DocumentFormat.OpenXml.Office2021.Drawing.Livefeed;
using System.Linq;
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
            String[] expectedHeadings = new String[] { "Architectural aims and framework", "Architectural model", "Use case view", "Logical view",
            "Process view", "Implementation view", "Deployment view", "Data view", "Security view", "3rd Party Components"};

            IEnumerable<String> headings = doc.GetHeadingsWithLevel(0).Concat(doc.GetHeadingsWithLevel(1)); 
            List<string> forFeedback = new List<string>();
            float score = 0;

            using PythonProcess process = PythonProcess.createProcess(duplicationScriptPath);
            process.Start();
            foreach (String expectedHeading in expectedHeadings)
            {
                float max_similarity = -1;
                foreach (string heading in headings)
                {
                    SimilarityDTO d = process.Interact<SimilarityDTO>(expectedHeading, heading);
                           
                    max_similarity = Math.Max(max_similarity, d.similarity);
                }

                if (max_similarity >= similarity_threshold)
                    score ++;
                else
                    forFeedback.Add(expectedHeading);

            }

            score /= expectedHeadings.Length;
            
            foreach (string feedback in forFeedback)
            {
                //Console.WriteLine(feedback);
            }
            return new ModuleResponse("Completeness", new decimal(score));
        }

        public void Train()
        {
            throw new NotImplementedException();
        }
    }
}
