using DocumentFormat.OpenXml.Packaging;
using Microsoft.VisualBasic.CompilerServices;
using webapi.Exceptions;

namespace webapi.DocumentParsers;

public class WordDocumentParser : DocumentParser
{
    private readonly WordprocessingDocument _file;
    
    public WordDocumentParser(IFormFile file) : base(file) 
    {
        if (System.IO.Path.GetExtension(file.FileName) != ".docx")
        {
            throw new InvalidFileTypeException("Expected: .docx, received: " +
                                               System.IO.Path.GetExtension(file.FileName));
        }
        
        using var stream = file.OpenReadStream();
        try
        {
            _file = WordprocessingDocument.Open(stream, false);
        } catch (Exception ex)
        {
            throw new CorruptedFileException("Parser could not open the file - " + file.FileName + ", it is most likely corrupted.");
        }
    }

    public override IEnumerable<string> getListOfParagraphs()
    {
        // get a list of paragraphs from the word document
        var paragraphs = _file.MainDocumentPart.Document.Body.Elements<DocumentFormat.OpenXml.Wordprocessing.Paragraph>();
        return paragraphs.Select(paragraph => paragraph.InnerText).Where(text => text.Trim().Count() > 0);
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
