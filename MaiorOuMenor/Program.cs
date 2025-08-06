class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Insira o primeiro numero: ");
        int numOne = int.Parse(Console.ReadLine());

        Console.WriteLine("Insira o segundo numero: ");
        int numTwo = int.Parse(Console.ReadLine());

        Console.WriteLine("Insira o terceiro numero: ");
        int numThree = int.Parse(Console.ReadLine());

        if (numOne > numTwo && numOne > numThree)
        {
            Console.WriteLine("Numero maior: " + numOne);
        }
        else if (numTwo > numOne && numTwo > numThree)
        {
            Console.WriteLine("Numero maior: " + numTwo);
        }
        else
        {
            Console.WriteLine("Numero maior: " + numThree);
        }

    }
}