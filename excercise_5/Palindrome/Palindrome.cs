Console.Write("Podaj tekst: ");
string text = Console.ReadLine() ?? "";

Console.WriteLine(IsPalindrome(text) ? "To jest palindrom!" : "To nie jest palindrom!");

static bool IsPalindrome(string input)
{
    string cleanedInput = new string(input.Where(char.IsLetterOrDigit).ToArray()).ToLower();

    if (string.IsNullOrEmpty(cleanedInput))
    {
        return false;
    }

    return cleanedInput.SequenceEqual(cleanedInput.Reverse());
}