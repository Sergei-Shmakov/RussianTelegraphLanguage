namespace RussianTelegraphLanguage;

public sealed class TextStatistics
{
    public int TotalLetters { get; init; }

    public Dictionary<char, LetterFrequency> LetterFrequencies { get; init; } = new();
}

public sealed class LetterFrequency
{
    public int Count { get; init; }
    public double Probability { get; init; }
}
