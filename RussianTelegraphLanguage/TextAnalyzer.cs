namespace RussianTelegraphLanguage;

public sealed class TextAnalyzer
{
    public static readonly string RussianAlphabet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";

    public static string Normalize(string text)
    {
        return new string(text
            .ToLowerInvariant()
            .Where(RussianAlphabet.Contains)
            .ToArray());
    }

    public TextStatistics Analyze(string text)
    {
        string letters = Normalize(text);
        var frequencies = new Dictionary<char, LetterFrequency>();

        foreach (char letter in RussianAlphabet)
        {
            int count = letters.Count(c => c == letter);
            frequencies[letter] = new LetterFrequency
            {
                Count = count,
                Probability = letters.Length == 0 ? 0 : (double)count / letters.Length
            };
        }

        return new TextStatistics
        {
            TotalLetters = letters.Length,
            LetterFrequencies = frequencies
        };
    }
}
