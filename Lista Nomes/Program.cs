internal class Program
{
    private static void Main(string[] args)
    {
        string[] nomes = { "Ana", "Bruno", "Carlos", "Daniela", "Eduardo" };

        foreach (string nome in nomes)
        {
            Console.WriteLine($"Bem-vindo, {nome}");
        }
    }
}