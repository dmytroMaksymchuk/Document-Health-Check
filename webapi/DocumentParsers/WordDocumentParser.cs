using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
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

    public override IEnumerable<string> GetParagraphs()
    {
        return JustText().Where(e => e.Key.Equals("paragraph")).Select(e => e.Value);
    }
    public override IEnumerable<string> GetHeadings()
    {
        return JustText().Where(e => e.Key.StartsWith("heading")).Select(e => e.Value);
    }

    public override IEnumerable<string> GetFirstTableFirstRow()
    {
        var tables = _file.MainDocumentPart.Document.Body.Elements<Table>();
        // get a first column of the first table
        var table = tables.First();
        var rows = table.Elements<TableRow>();
        return rows.Select(row => row.InnerText);
    }

    public override IEnumerable<KeyValuePair<string, string>> JustText()
    {
        var parsedText = new List<KeyValuePair<string, string>>();
        var paragraphs = _file.MainDocumentPart.Document.Body.Elements<Paragraph>();

        foreach (Paragraph p in paragraphs)
        {
            var entry = GetHeadingFromParagraph(p) ?? GetListItemFromParagraph(p) ?? GetPlainParagraph(p);
            if (entry != null)
                parsedText.Add(entry.Value); //this gets the vallue from the nullable wrapper. it's not Value from the pair 
        }

        return parsedText;
    }

    public KeyValuePair<string, string>? GetPlainParagraph(Paragraph p)
    {
        string text = p.InnerText;
        if (p.InnerText.Length > 0)
            return new KeyValuePair<string, string>("paragraph", text);
        return null;
    }

    public KeyValuePair<string, string>? GetHeadingFromParagraph(Paragraph p)
    {
        if (p.ParagraphProperties != null && p.ParagraphProperties.ParagraphStyleId != null)
        {
            string styleId = p.ParagraphProperties.ParagraphStyleId.Val;
            if (styleId.StartsWith("Heading"))
            {
                int level = int.Parse(styleId.Substring("Heading".Length));
                string text = p.InnerText;

                if (p.InnerText.Length > 0)
                    return new KeyValuePair<string, string>("heading" + level, text);
            }
        }
        return null;
    }

    public KeyValuePair<string, string>? GetListItemFromParagraph(Paragraph p)
    {
        var parsedList = new List<KeyValuePair<string, string>>();
        if (p.ParagraphProperties != null && p.ParagraphProperties.ParagraphStyleId != null && p.ParagraphProperties.NumberingProperties != null)
        {
            var listLevelProperties = p.ParagraphProperties.NumberingProperties.GetFirstChild<NumberingLevelReference>();
            if (listLevelProperties != null)
            {
                int level = int.Parse(listLevelProperties.Val);

                string text = p.InnerText;
                if (p.InnerText.Length > 0)
                    return new KeyValuePair<string, string>("list" + level, text);
            }
        }

        return null;
    }

}
