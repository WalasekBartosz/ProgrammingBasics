const int count = 12;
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

Console.WriteLine("\nTablica:");
Console.WriteLine(string.Join(" ", numbers));

bool[] visited = new bool[count];
List<int> singlesList = [];
int distinctCount = 0;
bool hasDuplicates = false;

Console.WriteLine("\nPowtarzające się liczby:");

for (int i = 0; i < numbers.Length; i++)
{
    if (visited[i])
    {
        continue;
    }

    distinctCount++;
    int occurrences = 1;

    for (int j = i + 1; j < numbers.Length; j++)
    {
        if (numbers[i] == numbers[j])
        {
            occurrences++;
            visited[j] = true;
        }
    }

    if (occurrences > 1)
    {
        Console.WriteLine($"{numbers[i]} - {occurrences} razy");
        hasDuplicates = true;
    }
    else
    {
        singlesList.Add(numbers[i]);
    }
}

if (!hasDuplicates)
{
    Console.WriteLine("Brak");
}

int[] singleNumbers = singlesList.ToArray();

Console.WriteLine($"\nLiczba unikalnych elementów: {distinctCount}");
Console.WriteLine("\nLiczby występujące tylko raz:");
Console.WriteLine(singleNumbers.Length > 0 ? string.Join(" ", singleNumbers) : "Brak");