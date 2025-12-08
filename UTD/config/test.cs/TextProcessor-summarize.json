using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public class TextProcessor
{
    private Regex sentSplit;
    private HashSet<string> stopwords;

    public TextProcessor()
    {
        sentSplit = new Regex(@"(?<=[.!?])\s+");

        stopwords = new HashSet<string>
        {
            "the", "and", "is", "in", "to", "of", "a",
            "for", "on", "with", "that", "this", "it"
        };
    }

    public string Summarize(string text, int n = 3)
    {
        var sentences = sentSplit
            .Split(text)
            .Select(s => s.Trim())
            .Where(s => !string.IsNullOrEmpty(s))
            .ToList();

        if (!sentences.Any())
            return "";

        var words = Regex.Matches(text.ToLower(), @"\w+")
                         .Select(m => m.Value);

        var freqs = words
            .Where(w => !stopwords.Contains(w))
            .GroupBy(w => w)
            .ToDictionary(g => g.Key, g => g.Count());

        if (freqs.Count == 0)
            return string.Join(" ", sentences.Take(n));

        var scored = sentences.Select(s =>
        {
            var sentenceWords = Regex.Matches(s.ToLower(), @"\w+")
                                     .Select(m => m.Value);
            int score = sentenceWords.Sum(w => freqs.ContainsKey(w) ? freqs[w] : 0);
            return (score, s);
        }).ToList();

        var top = scored
            .OrderByDescending(x => x.score)
            .Take(n)
            .ToList();


        var topSorted = top
            .OrderBy(x => sentences.IndexOf(x.s))
            .Select(x => x.s);

        return string.Join(" ", topSorted);
    }
}


public class Program
{
    public static void Main(string[] args)
    {
        var t = new TextProcessor();
        string text = "Machine learning is AI. It helps computers learn from data. Used in vision, NLP, recommendation.";
        Console.WriteLine(t.Summarize(text, 2));
    }
}
