namespace MyLib
{
    public class Matrix
    {
        public static double AverageDiagonal(double[,] matrix)
        {
            int n = matrix.GetLength(0);
            double sum = 0;
            for (int i = 0; i < n; i++)
            {
                sum += matrix[i, n - 1 - i];
            }
            return sum / n;
        }
    }
}
