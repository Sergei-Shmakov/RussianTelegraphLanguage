using RussianTelegraphLanguage;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

var analyzer = new TextAnalyzer();
var generator = new TextGenerator();
string sourceText = "";

while (true)
{
    Console.WriteLine("\n=== АНАЛИЗ РУССКОГО ТЕЛЕГРАФНОГО ТЕКСТА ===");
    Console.WriteLine("1. Ввести исходный текст");
    Console.WriteLine("2. Показать вероятности букв");
    Console.WriteLine("3. Сгенерировать тексты длиной 200 символов");
    Console.WriteLine("4. Показать исходный текст");
    Console.WriteLine("0. Выход");
    Console.Write("Выберите действие: ");

    switch (Console.ReadLine())
    {
        case "1":
            Console.WriteLine("\nВведите текст. Для завершения ввода напишите отдельной строкой END:");
            var lines = new List<string>();
            while (true)
            {
                string? line = Console.ReadLine();
                if (line is null || line.Trim().Equals("END", StringComparison.OrdinalIgnoreCase))
                    break;
                lines.Add(line);
            }

            sourceText = string.Join(Environment.NewLine, lines);
            if (analyzer.Analyze(sourceText).TotalLetters == 0)
                Console.WriteLine("В тексте не найдено русских букв. Введите другой текст.");
            else
                Console.WriteLine($"Текст сохранён. Найдено русских букв: {analyzer.Analyze(sourceText).TotalLetters}.");
            break;

        case "2":
            if (!EnsureText(sourceText)) break;
            PrintStatistics(analyzer.Analyze(sourceText));
            break;

        case "3":
            if (!EnsureText(sourceText)) break;
            var statistics = analyzer.Analyze(sourceText);
            PrintStatistics(statistics);

            Console.WriteLine("\nА) Равновероятная генерация:");
            PrintGenerated(generator.GenerateUniform(200));

            Console.WriteLine("\nБ) Генерация по рассчитанным вероятностям:");
            PrintGenerated(generator.GenerateByFrequencies(statistics, 200));

            Console.WriteLine("\nВ) Модель с одной предыдущей буквой:");
            PrintGenerated(generator.GenerateMarkov(sourceText, 1, 200, statistics));

            Console.WriteLine("\nГ) Модели с контекстом от 2 до 20 букв:");
            for (int order = 2; order <= 20; order++)
            {
                Console.WriteLine($"\nКонтекст длиной {order}:");
                PrintGenerated(generator.GenerateMarkov(sourceText, order, 200, statistics));
            }
            break;

        case "4":
            Console.WriteLine(string.IsNullOrWhiteSpace(sourceText) ? "Исходный текст ещё не введён." : sourceText);
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Неизвестная команда.");
            break;
    }
}

static bool EnsureText(string text)
{
    if (!string.IsNullOrWhiteSpace(text) && TextAnalyzer.Normalize(text).Length > 0)
        return true;

    Console.WriteLine("Сначала введите исходный текст (пункт 1).");
    return false;
}

static void PrintStatistics(TextStatistics statistics)
{
    Console.WriteLine("\nБуква | Количество | Вероятность");
    Console.WriteLine("--------------------------------");
    foreach (var item in statistics.LetterFrequencies)
        Console.WriteLine($"{item.Key,5} | {item.Value.Count,10} | {item.Value.Probability:P4}");
    Console.WriteLine("--------------------------------");
    Console.WriteLine($"Всего букв: {statistics.TotalLetters}");
}

static void PrintGenerated(string text)
{
    Console.WriteLine(text);
    Console.WriteLine($"Длина: {text.Length} символов");
}
