class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Insira uma nota: ");
        int nota = int.Parse(Console.ReadLine());

        if (nota < 0)
        {
            Console.WriteLine("Insira uma nota valida!");
        }
        else if (nota >= 7)
        {
            Console.WriteLine("Aprovado!");
        }
        else if (nota < 6.9 && nota >= 5)
        {
            Console.WriteLine("Recuperação");
        }
        else
        {
            Console.WriteLine("Reprovado!");
        }
    }
}