class Program
{
    public static void Main(string[] args)
    {
        int notaTotal = 0;
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine("Digite a Nota " + (i + 1) + ": ");
            notaTotal += int.Parse(Console.ReadLine());
        }
        Console.WriteLine("Média: " + (notaTotal / 2));
    }
}