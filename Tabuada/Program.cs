class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Insira um numero: ");
        int num = int.Parse(Console.ReadLine());

        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine(num + " x " + i + " = " + (num * i));
        }
    }
}