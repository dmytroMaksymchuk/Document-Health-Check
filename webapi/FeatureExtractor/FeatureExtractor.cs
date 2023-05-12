using System.Collections;
using System.Text.RegularExpressions;

namespace webapi.FeatureExtractors;

public class FeatureExtractor
{
    public static int getNumberOfSyllables(string word)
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

    public static double FleschKincaid(string text)
    {
        Regex regexWords = new Regex("\\s+");
        Regex regexSentences = new Regex(".");
        string[] words = regexWords.Split(text).Select(x => x.Replace(".", "")).ToArray();
        double numSyllables = words.Select(x => getNumberOfSyllables(x)).Sum();
        double numWords = words.Length;
        double numSentences = regexSentences.Split(text).Length;

        return 206.835 - 1.015 * (numWords / numSentences) - 84.6 * (numSyllables / numWords);
    }
}