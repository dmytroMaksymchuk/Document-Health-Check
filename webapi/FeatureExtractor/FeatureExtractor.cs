using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using System.Collections;
using System.Data;
using System.Text.RegularExpressions;
using webapi.Data;
using webapi.Exceptions;

namespace webapi.FeatureExtractors;

public class FeatureExtractor
{

    public static float getNumberOfSyllables(string word)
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

    public static float FleschKincaid(string text)
    {
        Regex regexWords = new Regex("\\s+");
        Regex regexSentences = new Regex(".");
        string[] words = regexWords.Split(text).Select(x => x.Replace(".", "")).ToArray();
        float numSyllables = words.Select(x => getNumberOfSyllables(x)).Sum();
        float numWords = words.Length;
        float numSentences = regexSentences.Split(text).Length;

        return 206.835f - 1.015f * (numWords / numSentences) - 84.6f * (numSyllables / numWords);
    }

    public static float Familiarity(string text)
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

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int fam = int.Parse(reader.GetString(0));
                        sum += fam;
                        count += (fam == 0) ? 0 : 1;
                    }
                }

            }
            return (count == 0) ? 0 : sum / count;
        }     
    }

}