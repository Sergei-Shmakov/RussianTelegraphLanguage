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
        if (order < 1)
            throw new ArgumentOutOfRangeException(nameof(order));

        string source = TextAnalyzer.Normalize(sourceText);
        if (source.Length == 0 || length == 0)
            return string.Empty;

        // По условию первая буква выбирается по вероятностям из пункта Б.
        string result = GenerateByFrequencies(statistics, 1);

        while (result.Length < length)
        {
            int contextLength = Math.Min(order, result.Length);
            char? next = null;

            // Если контекст не встретился, постепенно сокращаем его длину.
            while (contextLength >= 1 && next is null)
            {
                string context = result[^contextLength..];
                next = FindNextLetterFromRandomPosition(source, context);
                contextLength--;
            }

            // Если подходящего продолжения в исходном тексте нет,
            // используем распределение вероятностей из пункта Б.
            result += next.HasValue
                ? next.Value
                : GenerateByFrequencies(statistics, 1);
        }

        return result;
    }

    private char? FindNextLetterFromRandomPosition(string source, string context)
    {
        // Рассматриваем только позиции, после которых в исходном тексте
        // есть хотя бы одна следующая буква.
        int validPositions = source.Length - context.Length;
        if (validPositions <= 0)
            return null;

        // Выбираем случайное место, затем движемся вперёд по тексту
        // до первого вхождения текущего контекста.
        int startPosition = _random.Next(validPositions);

        for (int offset = 0; offset < validPositions; offset++)
        {
            int position = (startPosition + offset) % validPositions;

            if (source.AsSpan(position, context.Length).SequenceEqual(context.AsSpan()))
                return source[position + context.Length];
        }

        return null;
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
                if (value < cumulative || j == letters.Length - 1)
                {
                    result[i] = letters[j];
                    break;
                }
            }
        }

        return new string(result);
    }
}
