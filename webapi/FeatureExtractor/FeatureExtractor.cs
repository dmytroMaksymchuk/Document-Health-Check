using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using java.io;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using opennlp.tools.postag;
using System.Collections;
using System.Data;
using System.Text.RegularExpressions;
using webapi.Data;
using webapi.Exceptions;
using opennlp.tools;
using DocumentFormat.OpenXml.Office2019.Drawing.Model3D;
using opennlp.tools.tokenize;
using Console = java.io.Console;

namespace webapi.FeatureExtractors;

public class FeatureExtractorService

{
    private POSTaggerME _tagger;
    private Tokenizer _tokenizer;
    
    private HashSet<string> _adverbs = new HashSet<string>(){"RB", "RBR", "RBS", "WRB"};
    private HashSet<string> _adjectives = new HashSet<string>() {"JJ", "JJR", "JJS"};
    private HashSet<string> _nonModalVerbs = new HashSet<string>(){"VB", "VBD", "VBG", "VBN", "VBP", "VBZ"};

    public void SetTagger(POSTaggerME tagger)
    {
        _tagger = tagger;
    }

    public void SetTokenizer(Tokenizer tokenizer)
    {
        _tokenizer = tokenizer;
    }
    public POSTaggerME GetTagger()
    {
        if (_tagger != null) {
            return _tagger;
        }
        
        using InputStream modelIn = new FileInputStream("Data/en-pos-maxent.bin");
        POSModel model = new POSModel(modelIn);
        _tagger = new POSTaggerME(model);
        return _tagger;
    }

    public Tokenizer GetTokenizer()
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
    public float GetNumberOfSyllables(string word)
    {
        int wordLength = word.Length;
        int syllable_count = 0;
        ISet<Char> vowels = new HashSet<Char>() {'a', 'e', 'i', 'o', 'u', 'y'};
        
        if (vowels.Contains(word[0])) {
            syllable_count++;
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

    public float FleschKincaid(string text)
    {
        var tokenizer = GetTokenizer();
        Regex regexPunctuation = new Regex(@"\p{P}");
        Regex regexSentences = new Regex(@"\\s+");
        string[] words = tokenizer.tokenize(regexPunctuation.Replace(text, ""));
        float numSyllables = words.Select(GetNumberOfSyllables).Sum();
        float numWords = words.Length;
        float numSentences = regexSentences.Split(text).Length;

        return 206.835f - 1.015f * (numWords / numSentences) - 84.6f * (numSyllables / numWords);
    }

    public float Ver(string text)
    {
        var tokenizer = GetTokenizer();
        var tagger = GetTagger();
        Regex regexPunctuation = new Regex(@"\p{P}");
        string[] words = tokenizer.tokenize(regexPunctuation.Replace(text, ""));
        float numWords = words.Length;

        string[] tags = tagger.tag(tokenizer.tokenize(text));
        return tags.Where(x => _nonModalVerbs.Contains(x)).ToArray().Length / numWords;
    }
    
    public float GunningFog(string text)
    {
        var tokenizer = GetTokenizer();
        Regex regexPunctuation = new Regex(@"\p{P}");
        Regex regexSentences = new Regex(@"\\s+");
        string[] words = tokenizer.tokenize(regexPunctuation.Replace(text, ""));
        float numWords = words.Length;
        float numSentences = regexSentences.Split(text).Length;
        float numComplexWords = words.Select(GetNumberOfSyllables).Count(x => x >= 3);

        return 0.4f * ((numWords / numSentences) + 100f * (numComplexWords / numWords));
    }

    public float Familiarity(string text)
    {
        Regex regexWords = new Regex("\\s+");
        string[] words = regexWords.Split(text).Select(x => x.Replace(".", "")).ToArray(); 

        using (var connection = new SqliteConnection("Data Source=Data/mrc2.db"))
        {
            connection.Open();

            
            float sum = 0;
            float count = 0;
            foreach (string word in words)
            {
                var command = connection.CreateCommand();
                command.CommandText =
                    @"
                    SELECT fam
                    FROM word
                    WHERE word = $word
                    ";
                command.Parameters.AddWithValue("$word", word.ToUpper());

                using var reader = command.ExecuteReader();
                if (!reader.Read()) continue;
                int fam = int.Parse(reader.GetString(0));
                sum += fam;
                count += (fam == 0) ? 0 : 1;
            }
            return (count == 0) ? 0 : sum / count;
        }     
    }

    public float Modvar(string text)
    {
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