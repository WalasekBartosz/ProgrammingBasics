const int count = 10;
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

Console.WriteLine($"\nTablica przed sortowaniem: {string.Join(" ", numbers)}");

for (int i = 0; i < numbers.Length - 1; i++)
{
    int minIndex = i;
    for (int j = i + 1; j < numbers.Length; j++)
    {
        if (numbers[j] < numbers[minIndex])
        {
            minIndex = j;
        }
    }
    if (minIndex != i)
    {
        (numbers[i], numbers[minIndex]) = (numbers[minIndex], numbers[i]);
    }
}

Console.WriteLine($"Tablica po sortowaniu rosnącym: {string.Join(" ", numbers)}");

for (int i = 0; i < numbers.Length / 2; i++)
{
    int oppositeIndex = numbers.Length - 1 - i;
    (numbers[i], numbers[oppositeIndex]) = (numbers[oppositeIndex], numbers[i]);
}

Console.WriteLine($"Tablica po sortowaniu malejącym: {string.Join(" ", numbers)}");