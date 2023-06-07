using webapi.Data.DTO;
using webapi.DocumentModule.Implementations.FormalStyle.PythonModel;
using webapi.DocumentParsers;
using webapi.Python;
using Exception = System.Exception;

namespace webapi.DocumentModule.Implementations.FormalStyle;

public class FormalStyleModule : IModule
{
    public string Name { get; } = "FormalStyle";

    public ModuleResponse Evaluate(DocumentParser parser)
    {
        float score = 0.0f;
        var paragraphs = parser.GetParagraphs();
        string path = "./DocumentModule/Implementations/FormalStyle/PythonModel/formalize.py";
        if (!Directory.Exists(path))
        {
            var a = 5;
        }
            
        if(!paragraphs.Any())
        {
            return new ModuleResponse("formal style", new decimal(0.0));
        }
            
        for (int i = 0; i < paragraphs.Count(); i++)
        {
            var par1 = paragraphs.ElementAt(i);

            try
            {
                using PythonProcess p = PythonProcess.createProcess(path, par1);
                p.Start().Wait();

                Score s = p.Read<Score>().Result;
                score += s.score;
            } catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
                
        }
        var finalScore = (score / paragraphs.Count()) * 10;
        return new ModuleResponse(this.Name, new decimal(finalScore));
    }

    public void Train()
    {
        // Fine tuning could be done here
    }
}