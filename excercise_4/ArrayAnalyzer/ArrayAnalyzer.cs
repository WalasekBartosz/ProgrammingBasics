int[] numbers = new int[10];
bool isValid;

do
{
    isValid = true;

    Console.Write("Podaj 10 liczb: ");
    string? input = Console.ReadLine();
    string[] parts = (input ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);

    if (parts.Length != 10)
    {
        Console.WriteLine("Nieprawidłowa ilość liczb. Wprowadź dokładnie 10 liczb.");
        isValid = false;
        continue;
    }

    for (int i = 0; i < parts.Length; i++)
    {
        if (!int.TryParse(parts[i], out numbers[i]))
        {
            Console.WriteLine($"Podana wartość '{parts[i]}' nie jest poprawną liczbą całkowitą.");
            isValid = false;
            break;
        }
    }
} while (!isValid);

Console.WriteLine($"\nElementy tablicy: {string.Join(" ", numbers)}");
Console.WriteLine($"Suma: {numbers.Sum()}");
Console.WriteLine($"Średnia: {numbers.Average()}");
Console.WriteLine($"Największa liczba: {numbers.Max()}");
Console.WriteLine($"Najmniejsza liczba: {numbers.Min()}");
Console.WriteLine($"Indeks największej liczby: {Array.IndexOf(numbers, numbers.Max())}");
Console.WriteLine($"Liczby większe od średniej: {string.Join(" ", numbers.Where(n => n > numbers.Average()))}");