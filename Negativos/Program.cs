internal class Program
{
    private static void Main(string[] args)
    {
        int[] numeros = { -3, 5, -1, 8, 0, 7 };

        foreach (int num in numeros)
        {
            if (num > 0)
            {
                Console.WriteLine(num);
            }
        }
    }
}