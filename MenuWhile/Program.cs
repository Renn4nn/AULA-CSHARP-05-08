class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("1. Somar dois numeros");
        Console.WriteLine("2. Subtrair dois numeros");
        Console.WriteLine("3. Sair");
        Console.WriteLine("Insira uma opção: ");
        int menu = int.Parse(Console.ReadLine());

        while (menu != 3)
        {
            if (menu == 1)
            {
                Console.Write("Informe o primeiro numero: ");
                int x = int.Parse(Console.ReadLine());
                Console.Write("Informe o segundo numero: ");
                int y = int.Parse(Console.ReadLine());

                Console.WriteLine("A soma dos dois: " + (x + y));
            }
            else if (menu == 2)
            {
                Console.Write("Informe o primeiro numero: ");
                int x = int.Parse(Console.ReadLine());
                Console.Write("Informe o segundo numero: ");
                int y = int.Parse(Console.ReadLine());

                Console.WriteLine("A subtração dos dois: " + (x - y));
            }

            Console.WriteLine("1. Somar dois numeros");
            Console.WriteLine("2. Subtrair dois numeros");
            Console.WriteLine("3. Sair");
            Console.WriteLine("Insira uma opção: ");
            menu = int.Parse(Console.ReadLine());
        }
    }
}