using System.Reflection;

class Program
{
    public static void Main(string[] args)
    {
        int[] vetor = new int[10];

        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine("Numero[" + i + "]: ");
            vetor[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("Numero a ser pesquisado: ");
        int num = int.Parse(Console.ReadLine());
        bool flag = false;
        for (int i = 0; i < 10; i++)
        {
            if (vetor[i] == num)
            {
                Console.WriteLine("Numero no index " + i);
                flag = true;
                break;
            }
        }
        if (!flag)
        {
            Console.WriteLine("Numero não encontrado!");
        }
        
    }
}