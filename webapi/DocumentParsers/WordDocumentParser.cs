using System.Collections;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using jdk.nashorn.@internal.ir;
using webapi.Attributes;
using webapi.Exceptions;

namespace webapi.DocumentParsers;

/// <summary>
/// Specific documentParser for Microsoft Word documents (.docx) 
/// </summary>
[FileParser("application/vnd.openxmlformats-officedocument.wordprocessingml.document")]
public class WordDocumentParser : DocumentParser
{

    /// <summary>
    /// OpenXML representation of the to be parsed word file
    /// </summary>
    private readonly WordprocessingDocument _file;

    /// <summary>
    /// Constructor for the parser for Microsoft word documents making the document able to be parsed by openXML
    /// </summary>
    /// <param name="file">The Word document to be parsed</param>
    /// <param name="documentType">`The documentType of the document</param>
    /// <exception cref="UnsupportedFileTypeException">When the given file is not a word document</exception>
    /// <exception cref="CorruptedFileException">When the given file is corrupted</exception>
    public WordDocumentParser(IFormFile file, string documentType) : base(file, documentType) 
    {
        if (System.IO.Path.GetExtension(file.FileName) != ".docx")
        {
            throw new UnsupportedFileTypeException("Expected: .docx, received: " +
                                               System.IO.Path.GetExtension(file.FileName));
        }
        
        using var stream = file.OpenReadStream();
        try
        {
            _file = WordprocessingDocument.Open(stream, false);
        } catch (Exception ex)
        {
            throw new CorruptedFileException("Parser could not open the file - " + file.FileName +
                                             ", it is most likely corrupted.");
        }
    }

    /// <summary>
    /// Get a list of all the paragraphs in a document
    /// </summary>
    /// <returns>The list of all paragraphs in the document</returns>
    public override IEnumerable<string> GetParagraphs()
    {
        return JustText().Where(e => e.Key.Equals("paragraph")).Select(e => e.Value);
    }

    /// <summary>
    /// Get a list of all the headings in a document
    /// </summary>
    /// <returns>The list of all headings in the document</returns>
    public override IEnumerable<string> GetHeadings()
    {
        return JustText().Where(e => e.Key.StartsWith("heading")).Select(e => e.Value);
    }

    /// <summary>
    /// Get a list of all headings with a specific level of indent
    /// </summary>
    /// <returns>The list of all headings in the document</returns>
    public override IEnumerable<string> GetHeadingsWithLevel(int level)
    {
        return JustText().Where(e => e.Key.StartsWith("heading"+level)).Select(e => e.Value);
    }

    /// <summary>
    /// Get The first row of the first table in the document
    /// </summary>
    /// <returns>The list of text in the first row in the first table of the document</returns>
    public override IEnumerable<string> GetFirstTableFirstRow()
    {
        var tables = _file.MainDocumentPart.Document.Body.Elements<Table>();
        // get a first column of the first table
        var table = tables.First();
        var rows = table.Elements<TableRow>();
        return rows.Select(row => row.InnerText);
    }

    /// <summary>
    /// Get all text in the document as plain text with joined with their original type
    /// </summary>
    /// <returns>A list of keyValue pairs where all the text in a document is stored as plain text with its key being the original type</returns>
    public override IEnumerable<KeyValuePair<string, string>> JustText()
    {
        var parsedText = new List<KeyValuePair<string, string>>();
        var paragraphs = _file.MainDocumentPart.Document.Body.Elements<Paragraph>();

        foreach (Paragraph p in paragraphs)
        {
            var entry = GetHeadingFromParagraph(p) ?? GetListItemFromParagraph(p) ?? GetPlainParagraph(p);
            if (entry != null)
                parsedText.Add(entry.Value); //this gets the value from the nullable wrapper. it's not Value from the pair 
        }

        return parsedText;
    }

    /// <summary>
    /// Gets the plain text from a paragraph
    /// </summary>
    /// <param name="p">The paragraph to parse</param>
    /// <returns>A keyValue pair of the plain text in a paragraph with its key being the type of the text.
    /// Returns null if it does not exist</returns>
    public KeyValuePair<string, string>? GetPlainParagraph(Paragraph p)
    {
        if (p.InnerText.Length == 0)
            return null;
        
        string text = p.InnerText;
        if(text.Split(".").Length > 1) return new KeyValuePair<string, string>("paragraph", text);
        return null;
    }

    /// <summary>
    /// Gets the heading text form a paragraph
    /// </summary>
    /// <param name="p">The paragraph to parse</param>
    /// <returns>A keyValue pair of the heading text in a paragraph with its key being the type of the text.
    /// Returns null if it does not exist</returns>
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

    /// <summary>
    /// Gets a list item out of a paragraph
    /// </summary>
    /// <param name="p">The paragraph to parse</param>
    /// <returns>A keyValue pair of a list item in a paragraph with its key being the type of the text.
    /// Returns null if it does not exist</returns>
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

    public override IEnumerable<string> GetTitlePageMetaData()
    {
        var tables = _file.MainDocumentPart.Document.Body.Elements<Table>();
        if (!tables.Any())
            return null;
        var rows = tables.First().Elements<TableRow>();
        if (rows.Count() != 4)
            return null;

        return rows.Select(row => row.InnerText);
    }

    public override List<IEnumerable<string>> GetDocumentHistoryTable()
    {
        var tables = _file.MainDocumentPart.Document.Body.Elements<Table>();
        if(!tables.Any())
            return null;
        var rows = tables.ElementAt(1).Elements<TableRow>();
        List<IEnumerable<string>> data = new List<IEnumerable<string>>();
        foreach (var row in rows)
        {
            var cells = row.Elements<TableCell>();
            var cellData = cells.Select(cell => cell.InnerText);
            data.Add(cellData);
        }

        return data;
    }

}
