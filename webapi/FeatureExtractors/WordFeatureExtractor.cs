using DocumentFormat.OpenXml.Packaging;
using webapi.Exceptions;

namespace webapi.FeatureExtractors;

public class WordFeatureExtractor : AbstractFeatureExtractor
{
    private readonly WordprocessingDocument _file;
    
    public WordFeatureExtractor(IFormFile file) : base(file)
    {
        if (file.ContentType != "application/vnd.openxmlformats-officedocument.wordprocessingml.document")
        {
            throw new InvalidFileTypeException("Expected: .docx, received: " +
                                               file.ContentType.Replace("application/", ""));
        }
        
        using var stream = file.OpenReadStream();
        _file = WordprocessingDocument.Open(stream, false);
    }

    public override IEnumerable<string> getListOfParagraphs()
    {
        // get a list of paragraphs from the word document
        var paragraphs = _file.MainDocumentPart.Document.Body.Elements<DocumentFormat.OpenXml.Wordprocessing.Paragraph>();
        return paragraphs.Select(paragraph => paragraph.InnerText);
    }

    public override IEnumerable<string> getListOfHeadings()
    {
        throw new NotImplementedException();
    }

    public override IEnumerable<string> getFirstTableFirstRow()
    {
        var tables = _file.MainDocumentPart.Document.Body.Elements<DocumentFormat.OpenXml.Wordprocessing.Table>();
        // get a first column of the first table
        var table = tables.First();
        var rows = table.Elements<DocumentFormat.OpenXml.Wordprocessing.TableRow>();
        return rows.Select(row => row.InnerText);
    }
}
