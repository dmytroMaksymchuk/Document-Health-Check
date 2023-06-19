using java.io;
using opennlp.tools.postag;
using opennlp.tools.tokenize;

namespace webapi.FeatureExtractor;

/// <summary>
/// Natural language processing service meant for handling all kinds of requests
/// that have something to do with natural language processing
/// The available services are tagging and tokenizing text.
/// </summary>
public class NLPService
{
    /// <summary>
    /// Location of where the taggerModel stored
    /// </summary>
    private const string TaggerModelLocation = "Data/en-pos-maxent.bin";

    /// <summary>
    /// Location of where the tokenizerModel is stored
    /// </summary>
    private const string TokenizerModelLocation = "Data/en-token.bin";

    /// <summary>
    /// Tagger for classifying the type of a word
    /// </summary>
    private POSTaggerME? _tagger;

    /// <summary>
    /// Tokenizer for creating specific tokens out of words to classify them
    /// </summary>
    private Tokenizer? _tokenizer;
    
    /// <summary>
    /// Constructor for the NLPService
    /// </summary>
    public NLPService() { }

    /// <summary>
    /// Creates a new tagger or tokenizer if they were not instantiated earlier
    /// The tagger and tokenizer are then loaded from their respective files
    /// </summary>
    public void CreateTaggerTokenizer()
    {
        if (_tokenizer == null)
        {
            // Create tokenizer
            using InputStream stream = new FileInputStream(TokenizerModelLocation);
            TokenizerModel tokenizerModel = new TokenizerModel(stream);
            _tokenizer = new TokenizerME(tokenizerModel);
        }

        if (_tagger == null)
        {
            // Create Tagger
            using InputStream stream = new FileInputStream(TaggerModelLocation);
            POSModel taggerModel = new POSModel(stream);
            this._tagger = new POSTaggerME(taggerModel);
        }
    }

    /// <summary>
    /// Tokenizes the input with the defined tokenizer
    /// </summary>
    /// <param name="input">The input to tokenize</param>
    /// <returns>The tokenized input which is returned as an array of strings</returns>
    public virtual string[] Tokenize(string input)
    {
        CreateTaggerTokenizer();
        return _tokenizer.tokenize(input);
    }

    /// <summary>
    /// Tags the input with the defined tagger
    /// </summary>
    /// <param name="input">The input to tag</param>
    /// <returns>The tagged input which is returned as an array of rings</returns>
    public virtual string[] Tag(string[] input)
    {
        CreateTaggerTokenizer();
        return _tagger.tag(input);
    }
}