internal class Program
{
    private static void Main(string[] args)
    {
        double[] valores = { 2.5, 7.8, 1.2, 9.4, 6.3 };
        double maior = valores[0];

        foreach (double v in valores)
        {
            if (v > maior)
            {
                maior = v;
            }
        }

        Console.WriteLine("Maior valor: " + maior);
    }
}