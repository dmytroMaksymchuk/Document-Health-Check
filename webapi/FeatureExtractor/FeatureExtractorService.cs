using System.Globalization;
using System.Text.RegularExpressions;
using CsvHelper;
using CsvHelper.Configuration;
using java.io;
using opennlp.tools.postag;
using opennlp.tools.tokenize;
using webapi.Data.Entities;
using webapi.Exceptions;

namespace webapi.FeatureExtractor;

/// <summary>
/// Service for extracting features out of document data that can be used to evaluate documents.
/// </summary>
public static class FeatureExtractorService

{
    /// <summary>
    /// Path to the Mrc2 data file holding statistics about words
    /// </summary>
    private const string Mrc2File = "Data/mrc2.csv";

    /// <summary>
    /// Dictionary holding mappings between a word and its features
    /// </summary>
    private static Dictionary<string, WordStatistics>? Records { get; set; }
    
    /// <summary>
    /// Tagger for classifying the type of a word
    /// </summary>
    private static POSTaggerME? _tagger;

    /// <summary>
    /// Tokenizer for creating specific tokens out of words to classify them
    /// </summary>
    private static Tokenizer? _tokenizer;

    /// <summary>
    /// Set of adverb tokens for the ModVar metric
    /// </summary>
    private static readonly HashSet<string> Adverbs = new() {"RB", "RBR", "RBS", "WRB"};

    /// <summary>
    /// Set of adjective tokens for the ModVar metric
    /// </summary>
    private static readonly HashSet<string> Adjectives = new() {"JJ", "JJR", "JJS"};

    /// <summary>
    /// Set of non modal verb tokens fo he NonModalVerbsRatio metric
    /// </summary>
    private static readonly HashSet<string> NonModalVerbs = new() {"VB", "VBD", "VBG", "VBN", "VBP", "VBZ"};

    /// <summary>
    /// Setter for the records
    /// </summary>
    /// <param name="records"></param>
    public static void SetRecords(Dictionary<string, WordStatistics> records)
    {
        Records = records;
    }

    /// <summary>
    /// Getter for the records
    /// </summary>
    /// <returns>The records</returns>
    /// <exception cref="ReadFeatureExtractionException">When the application was not able to read the records</exception>
    public static Dictionary<string, WordStatistics> GetRecords()
    {
        if (Records != null)
        {
            return Records;
        }
        try
        {
            using var streamReader = new StreamReader(Mrc2File);
            var config = new CsvConfiguration(CultureInfo.InvariantCulture) { Delimiter = ";", Mode=CsvMode.NoEscape, MissingFieldFound = null };
            List<WordStatistics> records;
            using (var csvReader = new CsvReader(streamReader, config))
            {
                records = csvReader.GetRecords<WordStatistics>().ToList();
            }

            Dictionary<string, WordStatistics> dictionary = new Dictionary<string, WordStatistics>();
            foreach (var record in records)
            {
                dictionary.TryAdd(record.word, record);
            }

            return dictionary;
        }
        catch (Exception e)
        {
            throw new ReadFeatureExtractionException("Could not read the mrc2 dataset", e);
        }
    }
    
    /// <summary>
    /// Setter fo the tagger
    /// </summary>
    /// <param name="tagger"></param>
    public static void SetTagger(POSTaggerME tagger)
    {
        _tagger = tagger;
    }

    /// <summary>
    /// Setter for the tokenizer
    /// </summary>
    /// <param name="tokenizer"></param>
    public static void SetTokenizer(Tokenizer tokenizer)
    {
        _tokenizer = tokenizer;
    }

    /// <summary>
    /// Getter for the tagger
    /// </summary>
    /// <returns>The tagger</returns>
    public static POSTaggerME GetTagger()
    {
        if (_tagger != null) {
            return _tagger;
        }
        
        using InputStream modelIn = new FileInputStream("Data/en-pos-maxent.bin");
        POSModel model = new POSModel(modelIn);
        _tagger = new POSTaggerME(model);
        return _tagger;
    }

    /// <summary>
    /// Getter for the tokenizer
    /// </summary>
    /// <returns>The tokenizer</returns>
    public static Tokenizer GetTokenizer()
    {
        if (_tokenizer != null)
        {
            return _tokenizer;
        }

        using InputStream modelIn = new FileInputStream("Data/en-token.bin");
        TokenizerModel model = new TokenizerModel(modelIn);
        _tokenizer = new TokenizerME(model);
        return _tokenizer;
    }

    /// <summary>
    /// Creates an array of the words out of a piece of text
    /// </summary>
    /// <param name="text">The text to parse to individual words</param>
    /// <returns>The array of words</returns>
    public static string[] ToWords(string text)
    {
        var tokenizer = GetTokenizer();
        Regex regexPunctuation = new Regex(@"\p{P}");
        return tokenizer.tokenize(regexPunctuation.Replace(text, ""));
    }

    /// <summary>
    /// Finds the number of syllables in a word in the english language.
    /// This method has a greater than 90% accuracy and is otherwise very close to the real amount
    /// </summary>
    /// <param name="word">The word to process</param>
    /// <returns>The number of syllables in the given word</returns>
    public static float GetNumberOfSyllablesEnglish(string word)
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
    public static float FleschKincaid(string text)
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
    public static float NonModalVerbsRatio(string text)
    {
        text = text.Replace("\n", "");
        var tokenizer = GetTokenizer();
        var tagger = GetTagger();
        string[] words = ToWords(text);
        float numWords = words.Length;
        
        string[] tags = tagger.tag(tokenizer.tokenize(text));
        return tags.Where(x => NonModalVerbs.Contains(x)).ToArray().Length / numWords;
    }
    
    /// <summary>
    /// Computes the GunningFog metric on a piece of text
    /// </summary>
    /// <param name="text">The text to process</param>
    /// <returns>The GunningFog metric for the given text</returns>
    public static float GunningFog(string text)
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
    public static float Familiarity(string text)
    {
        text = text.Replace("\n", "");
        string[] words = ToWords(text);
        float sum = 0;
        float count = 0;

        var records = GetRecords();

        foreach (var word in words)
        {
            try
            {
                var mrc2Entry = (WordStatistics)records.GetValueOrDefault(word.ToUpper(), new WordStatistics());
                float fam = mrc2Entry.fam;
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
    public static float AgeOfAcquisition(string text)
    {
        text = text.Replace("\n", "");
        string[] words = ToWords(text);
        float sum = 0;
        float count = 0;

        var records = GetRecords();
        
        foreach (var word in words)
        {
            try
            {
                var mrc2Entry = records.GetValueOrDefault(word.ToUpper(), new WordStatistics());
                float aoa = mrc2Entry.aoa;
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
    public static float ModifierVariety(string text)
    {
        text = text.Replace("\n", "");
        var tokenizer = GetTokenizer();
        var tagger = GetTagger();
        string[] tags = tagger.tag(tokenizer.tokenize(text));

        float count = 0;
        foreach (var tag in tags)
        {
            if (Adverbs.Contains(tag) || Adjectives.Contains(tag))
            {
                count++;
            }
        }
        
        Regex regexPunctuation = new Regex(@"\p{P}");
        float numWords = tokenizer.tokenize(regexPunctuation.Replace(text, "")).Length;
        return count / numWords;
    }

}