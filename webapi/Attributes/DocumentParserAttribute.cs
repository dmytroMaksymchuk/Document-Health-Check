namespace webapi.Attributes;

/// <summary>
/// Attribute for indicating that a class is a AbstractDocumentParser for a
/// specified contentType
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false)]
public class DocumentParserAttribute : Attribute
{
    /// <summary>
    /// The contentType the parser accepts
    /// </summary>
    public string FileContentType { get; private set; }

    /// <summary>
    /// Creates an attribute for a documentParser class
    /// </summary>
    /// <param name="fileContentType">The contentType the parser accepts</param>
    public DocumentParserAttribute(string fileContentType)
    {
        FileContentType = fileContentType;
    }
}