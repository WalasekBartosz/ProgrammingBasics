const int rows = 4;
const int cols = 4;
const int totalCount = rows * cols;

int[,] matrix = new int[rows, cols];
bool isValid;

do
{
    isValid = true;

    Console.Write($"Podaj {totalCount} liczb: ");
    string? input = Console.ReadLine();
    string[] parts = (input ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);

    if (parts.Length != totalCount)
    {
        Console.WriteLine($"Nieprawidłowa ilość liczb. Wprowadź dokładnie {totalCount} liczb.");
        isValid = false;
        continue;
    }

    for (int i = 0; i < totalCount; i++)
    {
        if (!int.TryParse(parts[i], out int value))
        {
            Console.WriteLine($"Podana wartość '{parts[i]}' nie jest poprawną liczbą całkowitą.");
            isValid = false;
            break;
        }

        matrix[i / cols, i % cols] = value;
    }
} while (!isValid);

Console.WriteLine("\nTablica:\n");

for (int r = 0; r < matrix.GetLength(0); r++)
{
    for (int c = 0; c < matrix.GetLength(1); c++)
    {
        Console.Write($"{matrix[r, c],-4}");
    }
    Console.WriteLine();
}

int totalSum = 0;
int[] rowSums = new int[rows];
int[] colSums = new int[cols];
int max = matrix[0, 0];
int evenCount = 0;
int oddCount = 0;

for (int r = 0; r < matrix.GetLength(0); r++)
{
    for (int c = 0; c < matrix.GetLength(1); c++)
    {
        int value = matrix[r, c];

        totalSum += value;
        rowSums[r] += value;
        colSums[c] += value;

        if (value > max)
        {
            max = value;
        }

        if (value % 2 == 0)
        {
            evenCount++;
        }
        else
        {
            oddCount++;
        }
    }
}  

Console.WriteLine($"\nSuma wszystkich elementów: {totalSum}\n");

for (int r = 0; r < rowSums.Length; r++)
{
    Console.WriteLine($"Suma wiersza {r + 1}: {rowSums[r]}");
}

Console.WriteLine();

for (int c = 0; c < colSums.Length; c++)
{
    Console.WriteLine($"Suma kolumny {c + 1}: {colSums[c]}");
}

Console.WriteLine($"\nNajwiększy element: {max}");
Console.WriteLine($"Liczby parzyste: {evenCount}");
Console.WriteLine($"Liczby nieparzyste: {oddCount}");