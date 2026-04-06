internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Digite uma frase: ");
        string frase = Console.ReadLine();

        int contador = 0;

        foreach (char c in frase)
        {
            if (c == 'a' || c == 'A')
            {
                contador++;
            }
        }

        Console.WriteLine("Quantidade de 'a': " + contador);
    }
}