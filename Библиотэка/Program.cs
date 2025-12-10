using MyLib;
Console.WriteLine("Введите значение строки: ");
int n = int.Parse(Console.ReadLine());
Console.WriteLine("Введите значение столбца: ");
int k = int.Parse(Console.ReadLine());
Random random = new Random();
double[,] matrix = new double[n, k];
for (int i = 0; i < n; i++)
    for (int j = 0; j < k; j++)
        matrix[i, j] = random.Next(1, 9);
Console.WriteLine("Матрица:");
for (int i = 0; i < n; i++)
{
    for (int j = 0; j < k; j++)
        Console.Write(matrix[i, j] + "\t");
    Console.WriteLine();
}
double avg = Matrix.AverageDiagonal(matrix);
Console.WriteLine("\nСреднее арифметическое побочной диагонали: " + avg);