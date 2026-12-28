namespace RussianTelegraphLanguage;

public sealed class TextGenerator
{
    private readonly Random _random = new();

    public string GenerateUniform(int length)
    {
        string alphabet = TextAnalyzer.RussianAlphabet;
        return new string(Enumerable.Range(0, length)
            .Select(_ => alphabet[_random.Next(alphabet.Length)])
            .ToArray());
    }

    public string GenerateByFrequencies(TextStatistics statistics, int length)
    {
        var letters = statistics.LetterFrequencies
            .Where(x => x.Value.Count > 0)
            .Select(x => x.Key)
            .ToArray();

        if (letters.Length == 0)
            return GenerateUniform(length);

        var weights = letters.Select(c => statistics.LetterFrequencies[c].Probability).ToArray();
        return GenerateWeighted(letters, weights, length);
    }

    public string GenerateMarkov(string sourceText, int order, int length, TextStatistics statistics)
    {
        if (order < 1) throw new ArgumentOutOfRangeException(nameof(order));

        string source = TextAnalyzer.Normalize(sourceText);
        if (source.Length == 0) return GenerateUniform(length);

        // Начальный фрагмент берётся из исходного текста случайно.
        int startIndex = _random.Next(source.Length);
        int initialLength = Math.Min(order, length);
        string result = source.Substring(startIndex, Math.Min(initialLength, source.Length - startIndex));

        // Если случайный фрагмент оказался у конца исходного текста,
        // дополняем начальную последовательность случайными буквами по частотам.
        if (result.Length < initialLength)
            result += GenerateByFrequencies(statistics, initialLength - result.Length);

        while (result.Length < length)
        {
            int contextLength = Math.Min(order, result.Length);
            char? next = FindNextLetter(source, result[^contextLength..]);

            // При отсутствии продолжения постепенно уменьшаем контекст (backoff).
            while (next is null && contextLength > 1)
            {
                contextLength--;
                next = FindNextLetter(source, result[^contextLength..]);
            }

            if (next.HasValue)
                result += next.Value;
            else
                result += GenerateByFrequencies(statistics, 1);
        }

        return result[..length];
    }

    private char? FindNextLetter(string source, string context)
    {
        var candidates = new List<char>();

        for (int i = 0; i <= source.Length - context.Length - 1; i++)
        {
            if (source.AsSpan(i, context.Length).SequenceEqual(context.AsSpan()))
                candidates.Add(source[i + context.Length]);
        }

        return candidates.Count == 0 ? null : candidates[_random.Next(candidates.Count)];
    }

    private string GenerateWeighted(char[] letters, double[] weights, int length)
    {
        var result = new char[length];
        double totalWeight = weights.Sum();

        for (int i = 0; i < length; i++)
        {
            double value = _random.NextDouble() * totalWeight;
            double cumulative = 0;

            for (int j = 0; j < letters.Length; j++)
            {
                cumulative += weights[j];
                if (value <= cumulative)
                {
                    result[i] = letters[j];
                    break;
                }
            }
        }

        return new string(result);
    }
}
