namespace webapi.Attributes;

/// <summary>
/// Attribute for indicating that a class is a AbstractDocumentParser for a
/// specified contentType so it can be found on startup of the application
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false)]
public class DocumentModuleAttribute : Attribute
{
    /// <summary>
    /// Creates an attribute for a documentParser class
    /// </summary>
    public DocumentModuleAttribute() { }
}