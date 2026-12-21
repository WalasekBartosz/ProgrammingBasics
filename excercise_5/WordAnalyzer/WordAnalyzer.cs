using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

string[] words = ReadWords();
string[] longestWords = GetWordsByLength(words, words.Max(w => w.Length));
string[] shortestWords = GetWordsByLength(words, words.Min(w => w.Length));
double averageLength = words.Average(w => w.Length);

string longestLabel = longestWords.Length > 1 ? "Najdłuższe słowa" : "Najdłuższe słowo";
string shortestLabel = shortestWords.Length > 1 ? "Najkrótsze słowa" : "Najkrótsze słowo";

Console.WriteLine($"\nWszystkie słowa: {string.Join(", ", words)}");
Console.WriteLine($"Liczba słów: {words.Length}");
Console.WriteLine($"\n{longestLabel}: {string.Join(", ", longestWords)}");
Console.WriteLine($"{shortestLabel}: {string.Join(", ", shortestWords)}");
Console.WriteLine($"\nŚrednia długość słowa: {averageLength:F2}");

string letter = ReadLetter();
string[] matchingWords = GetWordsStartingWith(words, letter);
string matchingResult = matchingWords.Length > 0 ? string.Join(", ", matchingWords) : "Brak";

Console.WriteLine($"Słowa zaczynające się na literę '{letter}': {matchingResult}");

static string[] ReadWords()
{
    while (true)
    {
        Console.Write("Podaj zdanie: ");
        string text = Console.ReadLine() ?? "";

        string cleaned = new string(text.Select(c => char.IsLetterOrDigit(c) ? c : ' ').ToArray());
        string[] words = cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (words.Length > 0)
        {
            return words;
        }

        Console.WriteLine("Zdanie musi zawierać przynajmniej jedno słowo. Spróbuj ponownie.");
    }
}

static string ReadLetter()
{
    while (true)
    {
        Console.Write("\nPodaj literę: ");
        string letter = (Console.ReadLine() ?? "").Trim();

        if (letter.Length == 1 && char.IsLetter(letter[0]))
        {
            return letter;
        }

        Console.WriteLine("Wprowadź dokładnie jedną literę.");
    }
}

static string[] GetWordsByLength(string[] words, int targetLength)
{
    return words
        .Where(w => w.Length == targetLength)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToArray();
}

static string[] GetWordsStartingWith(string[] words, string letter)
{
    return words
        .Where(w => w.StartsWith(letter, StringComparison.OrdinalIgnoreCase))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToArray();
}