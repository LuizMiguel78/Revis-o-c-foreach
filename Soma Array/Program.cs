internal class Program
{
    private static void Main(string[] args)
    {
        int[] numeros = { 1, 2, 3, 4, 5 };
        int soma = 0;

        foreach (int num in numeros)
        {
            soma += num;
        }

        Console.WriteLine("Soma: " + soma);
    }
}