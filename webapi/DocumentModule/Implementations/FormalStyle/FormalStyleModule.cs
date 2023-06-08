using com.sun.xml.@internal.ws.wsdl.writer.document;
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
    
        if(!paragraphs.Any())
        {
            return new ModuleResponse("formal style", new decimal(0.0));
        }

        using PythonProcess p = PythonProcess.createProcess(path);
        p.Start();
        for (int i = 0; i < paragraphs.Count(); i++)
        {
            var par1 = paragraphs.ElementAt(i);

            Score s = p.Interact<Score>(par1);
            score += s.score;
        }
        var finalScore = (score / paragraphs.Count()) * 10;
        return new ModuleResponse(this.Name, new decimal(finalScore));
    }

    public void Train()
    {
        // Fine tuning could be done here
    }
}