class Program
{
    static void Main(string[] args)
    {
        Console.Write("Digite um número: ");
        int numero = int.Parse(Console.ReadLine());

        if (numero >= 10 && numero <= 50)
        {
            Console.WriteLine("O número está entre 10 e 50 (inclusive).");
        }
        else
        {
            Console.WriteLine("O número está FORA do intervalo de 10 a 50.");
        }
    }
}
