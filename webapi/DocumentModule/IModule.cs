using webapi.Data.DTO;
using webapi.DocumentParsers;

namespace webapi.DocumentModule;

/// <summary>
/// This is the general interface of a module that defines the behavior that any module needs
/// to adhere to the requirements of the framework
/// Every created module should take in the document to evaluate it on the modules specific
/// metrics and features, which the module then outputs in a specific format
/// </summary>
public interface IModule
{
    /// <summary>
    /// The name of the module
    /// </summary>
    string Name { get; }

    /// <summary>
    /// List of all the accepted document types for the module
    /// </summary>
    List<string> AcceptedDocumentTypes { get; }

    /// <summary>
    /// Evaluate a document on specific criteria with a standardized output
    /// </summary>
    /// <param name="doc">The parser holding he document that needs to be evaluated</param>
    /// <returns>A moduleResponse which holds the name of the module, the given score and submetrics</returns>
    public ModuleResponse Evaluate(AbstractDocumentParser doc);

    /// <summary>
    /// Train a module in the case that it uses a machine learning model for evaluating
    /// </summary>
    public void Train();
}