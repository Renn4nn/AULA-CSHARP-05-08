class Program
{
    public static void Main(string[] args)
    {
        int[,] matriz = new int[3, 3];
        int soma = 0;

        //Inserção de dados
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.WriteLine("Linha " + j + " Coluna " + i + ": ");
                matriz[i, j] = int.Parse(Console.ReadLine());
            }
        }

        //Impressão da tabela
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("");
            for (int j = 0; j < 3; j++)
            {
                if (i == j)
                {
                    soma += matriz[i, j];
                }
                Console.Write(matriz[i, j] + "\t");
            }
        }
        Console.WriteLine("\n \nSoma da diagonal principal: " + soma);
    }
}