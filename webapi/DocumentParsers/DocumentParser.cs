using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using webapi.Exceptions;

public abstract class DocumentParser
{
    private readonly IFormFile _file;

    protected DocumentParser(IFormFile file) 
        {
            this._file = file;
        }

    public abstract IEnumerable<string> GetParagraphs();
    public abstract IEnumerable<string> GetHeadings();
    public abstract IEnumerable<string> GetFirstTableFirstRow();
    public abstract IEnumerable<KeyValuePair<string, string>> JustText();
    
    //TODO: add more methods here
}