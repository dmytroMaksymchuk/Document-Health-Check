using java.io;
using webapi.Attributes;

namespace webapi.DocumentParsers;

/// <summary>
/// Abstract class for a parser with all kinds of ways to parse a document.
/// All parsers for specific document should implement all these methods so multiple
/// document types can be used without the class that is calling the parser knowing
/// which type of document is being used. This makes all parsers behave in the same
/// way, making it easier to use them.
/// </summary>
public abstract class DocumentParser
{
    /// <summary>
    /// The file that will be parsed using the parser
    /// </summary>
    private readonly IFormFile _file;

    /// <summary>
    /// The type of the document in the parser
    /// </summary>
    private string DocumentType { get; }


    /// <summary>
    /// Constructor for parsers, where the file is already included for all specific parsers.
    /// DocumentParsers need to implement a DocumentParser attribute, which is forced by this constructor
    /// </summary>
    /// <param name="file">The file that will be parsed</param>
    /// <param name="documentType">The string identifier of the type of the document</param>
    /// <exception cref="InvalidClassException">When a DocumentParser class does not implement the attribute</exception>
    protected DocumentParser(IFormFile file, string documentType)
    {
        Type type = GetType();
        if (type.IsDefined(typeof(DocumentParserAttribute), false) == false)
        {
            throw new InvalidClassException(type.FullName + " Does not have the correct DocumentParser annotation");
        }

        this._file = file;
        this.DocumentType = documentType;
    }

    /// <summary>
    /// Get a list of all the paragraphs in a document
    /// </summary>
    /// <returns>The list of all paragraphs in the document</returns>
    public abstract IEnumerable<string> GetParagraphs();

    /// <summary>
    /// Get a list of all the headings in a document
    /// </summary>
    /// <returns>The list of all headings in the document</returns>
    public abstract IEnumerable<string> GetHeadings();

    /// <summary>
    /// Get The first row of the first table in the document
    /// </summary>
    /// <returns>The list of text in the first row in the first table of the document</returns>
    public abstract IEnumerable<string> GetFirstTableFirstRow();

    /// <summary>
    /// Get all text in the document as plain text with joined with their original type
    /// </summary>
    /// <returns>A list of keyValue pairs where all the text in a document is stored as plain text with its key being the original type</returns>
    public abstract IEnumerable<KeyValuePair<string, string>> JustText();
    
    //TODO: add more methods here
}