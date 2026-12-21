char[] vowels = ['a', 'ą', 'e', 'ę', 'i', 'o', 'ó', 'u', 'y'];
int letterCount = 0;
int digitCount = 0;
int whitespaceCount = 0;
int vowelCount = 0;
int consonantCount = 0;

Console.Write("Podaj tekst: ");
string text = Console.ReadLine() ?? "";

foreach (char c in text)
{
    if (char.IsLetter(c))
    {
        letterCount++;
        if (vowels.Contains(char.ToLower(c)))
        {
            vowelCount++;
        }
        else
        {
            consonantCount++;
        }
    }
    else if (char.IsDigit(c))
    {
        digitCount++;
    }
    else if (char.IsWhiteSpace(c))
    {
        whitespaceCount++;
    }
}

Console.WriteLine($"\nLiczba znaków: {text.Length}");
Console.WriteLine($"Liczba liter: {letterCount}");
Console.WriteLine($"Liczba cyfr: {digitCount}");
Console.WriteLine($"Liczba spacji: {whitespaceCount}");
Console.WriteLine($"Liczba samogłosek: {vowelCount}");
Console.WriteLine($"Liczba spółgłosek: {consonantCount}");

Console.WriteLine($"\nWielkie litery: {text.ToUpper()}");
Console.WriteLine($"Małe litery: {text.ToLower()}");