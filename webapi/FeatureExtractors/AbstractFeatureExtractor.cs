namespace webapi.FeatureExtractors;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using webapi.Exceptions;

public abstract class AbstractFeatureExtractor
{
    private readonly IFormFile _file;

    protected AbstractFeatureExtractor(IFormFile file) 
        {
            this._file = file;
        }

    public abstract IEnumerable<string> getListOfParagraphs();
    public abstract IEnumerable<string> getListOfHeadings();
    public abstract IEnumerable<string> getFirstTableFirstRow();
}