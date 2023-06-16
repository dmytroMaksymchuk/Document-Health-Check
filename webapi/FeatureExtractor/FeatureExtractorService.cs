using System.Globalization;
using System.Text.RegularExpressions;
using CsvHelper;
using CsvHelper.Configuration;
using java.io;
using opennlp.tools.postag;
using opennlp.tools.tokenize;
using webapi.Data.Entities;
using webapi.Exceptions;
using webapi.Services;

namespace webapi.FeatureExtractor;

/// <summary>
/// Service for extracting features out of document data that can be used to evaluate documents.
/// </summary>
public class FeatureExtractorService

{
    /// <summary>
    /// Path to the Mrc2 data file holding statistics about words
    /// </summary>
    private const string Mrc2FilePath = "Data/mrc2.csv";

    /// <summary>
    /// Natural language processing service which handles the taggers and tokenizers
    /// </summary>
    private readonly NLPService? _NLPservice;

    /// <summary>
    /// Reader for CSV files
    /// </summary>
    private readonly CSVreader? _csvReader;

    /// <summary>
    /// Dictionary holding mappings between a word and its features
    /// </summary>
    private Dictionary<string, WordStatistics>? Records { get; set; }

    /// <summary>
    /// Set of adverb tokens for the ModVar metric
    /// </summary>
    private readonly HashSet<string> Adverbs = new() {"RB", "RBR", "RBS", "WRB"};

    /// <summary>
    /// Set of adjective tokens for the ModVar metric
    /// </summary>
    private readonly HashSet<string> Adjectives = new() {"JJ", "JJR", "JJS"};

    /// <summary>
    /// Set of non modal verb tokens fo he NonModalVerbsRatio metric
    /// </summary>
    private readonly HashSet<string> NonModalVerbs = new() {"VB", "VBD", "VBG", "VBN", "VBP", "VBZ"};

    /// <summary>
    /// Enumerable for caching the gathered wordStatistics form the CSV file
    /// </summary>
    private IEnumerable<WordStatistics>? _wordStatistics;

    /// <summary>
    /// Constructor for the featureExtractionService
    /// </summary>
    /// <param name="nlpService">The natural language processing service for taggers and tokenizers</param>
    /// <param name="csvReader">A CSV reader for reading CSV files</param>
    public FeatureExtractorService(NLPService? nlpService, CSVreader? csvReader)
    {
        _NLPservice = nlpService;
        _csvReader = csvReader;
    }

    /// <summary>
    /// Getter for the wordStatistics that are stored in th CSV file
    /// Caches the results because reading the CSV is a costly and slow operation
    /// </summary>
    /// <returns>All the wordStatistics in the CSV file</returns>
    private IEnumerable<WordStatistics> GetWordStatistics()
    {
        if (_wordStatistics == null)
        {
            _wordStatistics = _csvReader.ReadCSV<WordStatistics>(Mrc2FilePath);
        }
        return _wordStatistics;
    }
    /// <summary>
    /// Creates an array of the words out of a piece of text
    /// </summary>
    /// <param name="text">The text to parse to individual words</param>
    /// <returns>The array of words</returns>
    public virtual string[] ToWords(string text)
    {
        Regex regexPunctuation = new Regex(@"\p{P}");
        return _NLPservice.Tokenize(regexPunctuation.Replace(text, ""));
    }

    /// <summary>
    /// Finds the number of syllables in a word in the english language.
    /// This method has a greater than 90% accuracy and is otherwise very close to the real amount
    /// </summary>
    /// <param name="word">The word to process</param>
    /// <returns>The number of syllables in the given word</returns>
    public virtual float GetNumberOfSyllablesEnglish(string word)
    {
        int wordLength = word.Length;
        int syllableCount = 0;
        ISet<char> vowels = new HashSet<char>() {'a', 'e', 'i', 'o', 'u', 'y'};
        
        if (vowels.Contains(word[0])) {
            syllableCount++;
        }

        if (wordLength == 1 && vowels.Contains(word[0]))
        {
            return 1;
        }
        for (int i = 1; i < word.Length; i++)
        {
            if (vowels.Contains(word[i]) &&
                !(vowels.Contains(word[i - 1]))) {
                syllableCount++;
            }
        }

        if (word[word.Length - 1] == 'e')
        {
            syllableCount--;
        }

        if ((word[wordLength - 1] == 'e' && word[wordLength - 2] == 'l') &&
            wordLength > 2 && !(vowels.Contains(word[wordLength - 3]))) {
            syllableCount++;
        }

        if (syllableCount == 0)
        {
            syllableCount++;
        }

        return syllableCount;
    }

    /// <summary>
    /// Computes the FleschKincaid metric on a piece of text
    /// </summary>
    /// <param name="text">The text to process</param>
    /// <returns>The FleschKincaid metric for the given text</returns>
    public virtual float FleschKincaid(string text)
    {
        text = text.Replace("\n", "");
        Regex regexSentences = new Regex(@"\.");
        string[] words = ToWords(text);
        float numSyllables = words.Select(GetNumberOfSyllablesEnglish).Sum();
        float numWords = words.Length;
        float numSentences = regexSentences.Split(text).Length;

        return 206.835f - 1.015f * (numWords / numSentences) - 84.6f * (numSyllables / numWords);
    }

    /// <summary>
    /// Computes the non modal verbs ratio metric for a piece of text
    /// </summary>
    /// <param name="text">The text to process</param>
    /// <returns>The non modal verbs ratio metric for the given text</returns>
    public virtual float NonModalVerbsRatio(string text)
    {
        text = text.Replace("\n", "");
        string[] words = ToWords(text);
        float numWords = words.Length;
        
        string[] tags = _NLPservice.Tag(_NLPservice.Tokenize(text));
        return tags.Where(x => NonModalVerbs.Contains(x)).ToArray().Length / numWords;
    }
    
    /// <summary>
    /// Computes the GunningFog metric on a piece of text
    /// </summary>
    /// <param name="text">The text to process</param>
    /// <returns>The GunningFog metric for the given text</returns>
    public virtual float GunningFog(string text)
    {
        text = text.Replace("\n", "");
        Regex regexSentences = new Regex(@"\.");
        string[] words = ToWords(text);
        float numWords = words.Length;
        float numSentences = regexSentences.Split(text).Length;
        float numComplexWords = words.Select(GetNumberOfSyllablesEnglish).Count(x => x >= 3);
        
        return 0.4f * ((numWords / numSentences) + 100f * (numComplexWords / numWords));
    }

    /// <summary>
    /// Computes the familiarity metric on a piece of text
    /// </summary>
    /// <param name="text">The text to process</param>
    /// <returns>The familiarity metric for the given text</returns>
    public virtual float Familiarity(string text)
    {
        text = text.Replace("\n", "");
        string[] words = ToWords(text);
        float sum = 0;
        float count = 0;

        var records = GetWordStatistics();

        foreach (var word in words)
        {
            try
            {
                var mrc2Entry = records.FirstOrDefault(x => x.word.Equals(word.ToUpper()));
                float fam = (mrc2Entry == null) ? 0 : mrc2Entry.fam;
                sum += fam;
                count += (fam == 0) ? 0 : 1;
            }
            catch (KeyNotFoundException e)
            {
                // word doesnt appear in database -> skip it entirely
                continue;
            }
        }

        return (count == 0) ? 0 : sum / count;
    }

    /// <summary>
    /// Computes the age of acquisition for a piece of text
    /// </summary>
    /// <param name="text">The text to process</param>
    /// <returns>The age of of acquisition metric for the given text</returns>
    public virtual float AgeOfAcquisition(string text)
    {
        text = text.Replace("\n", "");
        string[] words = ToWords(text);
        float sum = 0;
        float count = 0;

        var records = GetWordStatistics();
        
        foreach (var word in words)
        {
            try
            {
                var mrc2Entry = records.FirstOrDefault(x => x.word.Equals(word.ToUpper()));
                float aoa = (mrc2Entry == null) ? 0 : mrc2Entry.aoa;
                sum += aoa;
                count += (aoa == 0) ? 0 : 1;
            }
            catch (KeyNotFoundException){}
        }
        return (count == 0) ? 0 : sum / count;
    }

    /// <summary>
    /// Computes the ModifierVariety metric for a piece of text
    /// </summary>
    /// <param name="text">The text to process</param>
    /// <returns>The ModifierVariety metric for the given text</returns>
    public virtual float ModifierVariety(string text)
    {
        text = text.Replace("\n", "");
        string[] tags = _NLPservice.Tag(_NLPservice.Tokenize(text));

        float count = 0;
        foreach (var tag in tags)
        {
            if (Adverbs.Contains(tag) || Adjectives.Contains(tag))
            {
                count++;
            }
        }
        
        Regex regexPunctuation = new Regex(@"\p{P}");
        float numWords = _NLPservice.Tokenize(regexPunctuation.Replace(text, "")).Length;
        return count / numWords;
    }

}