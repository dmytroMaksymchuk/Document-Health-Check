using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using java.io;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using opennlp.tools.postag;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using CsvHelper;
using CsvHelper.Configuration;
using DocumentFormat.OpenXml.Math;
using webapi.Data;
using webapi.Exceptions;
using opennlp.tools;
using DocumentFormat.OpenXml.Office2019.Drawing.Model3D;
using java.nio.channels;
using opennlp.tools.tokenize;
using Console = java.io.Console;
using java.util;
using static com.sun.tools.classfile.Dependencies;

namespace webapi.FeatureExtractors;

public static class FeatureExtractorService

{
    private static string _mrc2File = "Data/mrc2.csv";
    private static CsvReader? _mrc2Reader;
    private static Dictionary<string, Mrc2Model>? _records { get; set; }
    
    private static POSTaggerME? _tagger;
    private static Tokenizer? _tokenizer;
    
    private static HashSet<string> _adverbs = new HashSet<string>(){"RB", "RBR", "RBS", "WRB"};
    private static HashSet<string> _adjectives = new HashSet<string>() {"JJ", "JJR", "JJS"};
    private static HashSet<string> _nonModalVerbs = new HashSet<string>(){"VB", "VBD", "VBG", "VBN", "VBP", "VBZ"};


    public static void SetMrc2Map(Dictionary<String, Mrc2Model> records)
    {
        _records = records;
    }
    public static Dictionary<String, Mrc2Model> GetMrc2Map()
    {
        if (_records != null)
        {
            return _records;
        }
        try
        {
            using var streamReader = new StreamReader(_mrc2File);
            var config = new CsvConfiguration(CultureInfo.InvariantCulture) { Delimiter = ";", Mode=CsvMode.NoEscape, MissingFieldFound = null };
            List<Mrc2Model> records;
            using (var csvReader = new CsvReader(streamReader, config))
            {
                records = csvReader.GetRecords<Mrc2Model>().ToList();
            }

            Dictionary<String, Mrc2Model> dictionary = new Dictionary<String, Mrc2Model>();
            foreach (var record in records)
            {
                dictionary.Add(record.word, record);
            }

            return dictionary;
        }
        catch (Exception e)
        {
            throw new ReadFeatureExtraction("Could not read the mrc2 dataset");
        }
    }
    
    public static void SetTagger(POSTaggerME tagger)
    {
        _tagger = tagger;
    }

    public static void SetTokenizer(Tokenizer tokenizer)
    {
        _tokenizer = tokenizer;
    }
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

    public static string[] ToWords(string text)
    {
        var tokenizer = GetTokenizer();
        Regex regexPunctuation = new Regex(@"\p{P}");
        return tokenizer.tokenize(regexPunctuation.Replace(text, ""));
    }
    public static float GetNumberOfSyllables(string word)
    {
        int wordLength = word.Length;
        int syllable_count = 0;
        ISet<Char> vowels = new HashSet<Char>() {'a', 'e', 'i', 'o', 'u', 'y'};
        
        if (vowels.Contains(word[0])) {
            syllable_count++;
        }

        if (wordLength == 1 && vowels.Contains(word[0]))
        {
            return 1;
        }
        for (int i = 1; i < word.Length; i++)
        {
            if (vowels.Contains(word[i]) &&
                !(vowels.Contains(word[i - 1]))) {
                syllable_count++;
            }
        }

        if (word[word.Length - 1] == 'e')
        {
            syllable_count--;
        }

        if ((word[wordLength - 1] == 'e' && word[wordLength - 2] == 'l') &&
            wordLength > 2 && !(vowels.Contains(word[wordLength - 3]))) {
            syllable_count++;
        }

        if (syllable_count == 0)
        {
            syllable_count++;
        }

        return syllable_count;
    }

    public static float FleschKincaid(string text)
    {
        text = text.Replace("\n", "");
        Regex regexSentences = new Regex(@"\.");
        string[] words = ToWords(text);
        float numSyllables = words.Select(GetNumberOfSyllables).Sum();
        float numWords = words.Length;
        float numSentences = regexSentences.Split(text).Length;

        return 206.835f - 1.015f * (numWords / numSentences) - 84.6f * (numSyllables / numWords);
    }

    public static float Ver(string text)
    {
        text = text.Replace("\n", "");
        var tokenizer = GetTokenizer();
        var tagger = GetTagger();
        string[] words = ToWords(text);
        float numWords = words.Length;
        
        string[] tags = tagger.tag(tokenizer.tokenize(text));
        return tags.Where(x => _nonModalVerbs.Contains(x)).ToArray().Length / numWords;
    }
    
    public static float GunningFog(string text)
    {
        text = text.Replace("\n", "");
        Regex regexSentences = new Regex(@"\.");
        string[] words = ToWords(text);
        float numWords = words.Length;
        float numSentences = regexSentences.Split(text).Length;
        float numComplexWords = words.Select(GetNumberOfSyllables).Count(x => x >= 3);
        
        return 0.4f * ((numWords / numSentences) + 100f * (numComplexWords / numWords));
    }

    public static float Familiarity(string text)
    {
        text = text.Replace("\n", "");
        string[] words = ToWords(text);
        float sum = 0;
        float count = 0;

        var records = GetMrc2Map();

        foreach (var word in words)
        {
            try
            {
                var mrc2Entry = (Mrc2Model)records.GetValueOrDefault(word.ToUpper(), new Mrc2Model());
                float fam = mrc2Entry.fam;
                sum += fam;
                count += (fam == 0) ? 0 : 1;
            }
            catch (KeyNotFoundException e)
            {
                // Word doesnt appear in database -> skip it entirely
                continue;
            }
        }

        return (count == 0) ? 0 : sum / count;
    }

    public static float AoA_words(string text)
    {
        text = text.Replace("\n", "");
        string[] words = ToWords(text);
        float sum = 0;
        float count = 0;

        var records = GetMrc2Map();
        
        foreach (var word in words)
        {
            try
            {
                var mrc2Entry = (Mrc2Model)records.GetValueOrDefault(word.ToUpper(), new Mrc2Model());
                float aoa = mrc2Entry.aoa;
                sum += aoa;
                count += (aoa == 0) ? 0 : 1;
            }
            catch (KeyNotFoundException e)
            {
                // Word doesnt appear in database -> skip it entirely
                continue;
            }
        }
        return (count == 0) ? 0 : sum / count;
    }


    public static float Modvar(string text)
    {
        text = text.Replace("\n", "");
        var tokenizer = GetTokenizer();
        var tagger = GetTagger();
        string[] tags = tagger.tag(tokenizer.tokenize(text));

        float count = 0;
        foreach (var tag in tags)
        {
            if (_adverbs.Contains(tag) || _adjectives.Contains(tag))
            {
                count++;
            }
        }
        
        Regex regexPunctuation = new Regex(@"\p{P}");
        float numWords = tokenizer.tokenize(regexPunctuation.Replace(text, "")).Length;
        return count / numWords;
    }

}