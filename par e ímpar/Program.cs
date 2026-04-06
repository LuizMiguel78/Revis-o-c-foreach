internal class Program
{
    private static void Main(string[] args)
    {
        int[] numeros = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        Console.WriteLine("Pares:");
        foreach (int num in numeros)
        {
            if (num % 2 == 0)
            {
                Console.WriteLine(num);
            }
        }

        Console.WriteLine("Ímpares:");
        foreach (int num in numeros)
        {
            if (num % 2 != 0)
            {
                Console.WriteLine(num);
            }
        }
    }
}