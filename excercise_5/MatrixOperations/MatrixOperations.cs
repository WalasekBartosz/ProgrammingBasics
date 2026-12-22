const int size = 3;

int[,] matrixA = ReadMatrix("A", size);
int[,] matrixB = ReadMatrix("B", size);

Console.WriteLine();
PrintMatrix("Macierz A:", matrixA);
PrintMatrix("Macierz B:", matrixB);

int[,] sum = AddMatrices(matrixA, matrixB);
PrintMatrix("Wynik dodawania:", sum);

int[,] difference = SubtractMatrices(matrixA, matrixB);
PrintMatrix("Wynik odejmowania:", difference);

int[,] product = MultiplyMatrices(matrixA, matrixB);
PrintMatrix("Wynik mnożenia:", product);

int[,] transposedA = TransposeMatrix(matrixA);
PrintMatrix("Transpozycja macierzy A:", transposedA);

static int[,] ReadMatrix(string name, int size)
{
    int[,] matrix = new int[size, size];
    Console.WriteLine($"\nPodaj elementy macierzy {name} ({size}x{size}):");

    for (int row = 0; row < size; row++)
    {
        for (int col = 0; col < size; col++)
        {
            while (true)
            {
                Console.Write($"  [{row + 1}, {col + 1}]: ");
                if (int.TryParse(Console.ReadLine(), out int value))
                {
                    matrix[row, col] = value;
                    break;
                }

                Console.WriteLine("  Błąd: podaj poprawną liczbę całkowitą.");
            }
        }
    }

    return matrix;
}

static void PrintMatrix(string title, int[,] matrix)
{
    Console.WriteLine(title);

    int rows = matrix.GetLength(0);
    int cols = matrix.GetLength(1);

    for (int row = 0; row < rows; row++)
    {
        for (int col = 0; col < cols; col++)
        {
            Console.Write($"{matrix[row, col],6} ");
        }
        Console.WriteLine();
    }

    Console.WriteLine();
}

static int[,] AddMatrices(int[,] a, int[,] b)
{
    int rows = a.GetLength(0);
    int cols = a.GetLength(1);
    int[,] result = new int[rows, cols];

    for (int row = 0; row < rows; row++)
    {
        for (int col = 0; col < cols; col++)
        {
            result[row, col] = a[row, col] + b[row, col];
        }
    }

    return result;
}

static int[,] SubtractMatrices(int[,] a, int[,] b)
{
    int rows = a.GetLength(0);
    int cols = a.GetLength(1);
    int[,] result = new int[rows, cols];

    for (int row = 0; row < rows; row++)
    {
        for (int col = 0; col < cols; col++)
        {
            result[row, col] = a[row, col] - b[row, col];
        }
    }

    return result;
}

static int[,] MultiplyMatrices(int[,] a, int[,] b)
{
    int rows = a.GetLength(0);
    int cols = b.GetLength(1);
    int common = a.GetLength(1);
    int[,] result = new int[rows, cols];

    for (int row = 0; row < rows; row++)
    {
        for (int col = 0; col < cols; col++)
        {
            int sum = 0;
            for (int k = 0; k < common; k++)
            {
                sum += a[row, k] * b[k, col];
            }
            result[row, col] = sum;
        }
    }

    return result;
}

static int[,] TransposeMatrix(int[,] matrix)
{
    int rows = matrix.GetLength(0);
    int cols = matrix.GetLength(1);
    int[,] result = new int[cols, rows];

    for (int row = 0; row < rows; row++)
    {
        for (int col = 0; col < cols; col++)
        {
            result[col, row] = matrix[row, col];
        }
    }

    return result;
}