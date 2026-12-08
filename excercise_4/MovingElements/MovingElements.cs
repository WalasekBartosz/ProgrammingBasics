const int count = 8;
int[] numbers = new int[count];
bool isValid;

do
{
    isValid = true;

    Console.Write($"Podaj {count} liczb: ");
    string? input = Console.ReadLine();
    string[] parts = (input ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);

    if (parts.Length != count)
    {
        Console.WriteLine($"Nieprawidłowa ilość liczb. Wprowadź dokładnie {count} liczb.");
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

Console.WriteLine($"\nTablica początkowa: {string.Join(" ", numbers)}");

int lastElement = numbers[^1];

for (int i = numbers.Length - 1; i > 0; i--)
{
    numbers[i] = numbers[i - 1];
}

numbers[0] = lastElement;

Console.WriteLine($"Tablica po przesunięciu: {string.Join(" ", numbers)}");