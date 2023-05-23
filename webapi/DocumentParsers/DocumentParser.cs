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

    public abstract IEnumerable<string> getListOfParagraphs();
    public abstract IEnumerable<string> getListOfHeadings();
    public abstract IEnumerable<string> getFirstTableFirstRow();
    public abstract IEnumerable<KeyValuePair<string, string>> JustText();
    
    //TODO: add more methods here
}