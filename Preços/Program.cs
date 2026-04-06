internal class Program
{
    private static void Main(string[] args)
    {
        double[] precos = { 10.0, 20.0, 30.0 };

        foreach (double preco in precos)
        {
            double novoPreco = preco * 1.10;
            Console.WriteLine("Novo preço: " + novoPreco);
        }
    }
}