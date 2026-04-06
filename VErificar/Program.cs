internal class Program
{
    private static void Main(string[] args)
    {
        string[] frutas = { "maçã", "banana", "laranja", "uva", "manga" };

        Console.Write("Digite uma fruta: ");
        string busca = Console.ReadLine();

        bool encontrada = false;

        foreach (string fruta in frutas)
        {
            if (fruta.ToLower() == busca.ToLower())
            {
                encontrada = true;
                break;
            }
        }

        if (encontrada)
            Console.WriteLine("Fruta encontrada!");
        else
            Console.WriteLine("Fruta não encontrada.");
    }
}