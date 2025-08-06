class MainClass
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Insira um valor de saque: ");
        int saque = int.Parse(Console.ReadLine());

        if (saque % 2 == 0 && saque < 5)
        {
            Console.WriteLine("Insira um valor correto!");
        }
        else
        {
            Console.WriteLine("Notas de R$ 100 =" + (saque / 100));
            saque %= 100;

            Console.WriteLine("Notas de R$ 50 = " + (saque / 50));
            saque %= 50;

            Console.WriteLine("Notas de R$ 10 = " + (saque / 10));
            saque %= 10;

            Console.WriteLine("Notas de R$ 5 = " + (saque / 5));
            saque %= 5;

            Console.WriteLine("Notas de R$ 2 = " + (saque / 2));
            saque %= 2;
        }
    }
}