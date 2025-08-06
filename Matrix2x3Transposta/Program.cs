class Program
{
    public static void Main(string[] args)
    {
        int[,] matriz = new int[2, 3];
        int[,] transposta = new int[3, 2];

        //Inserção de dados
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.WriteLine("Linha " + i + " Coluna " + j + ": ");
                matriz[i, j] = int.Parse(Console.ReadLine());
            }
        }

        //Impressão da tabela original
        for (int i = 0; i < 2; i++)
        {
            Console.WriteLine("");
            for (int j = 0; j < 3; j++)
            {
                transposta[j, i] = matriz[i, j];
                Console.Write(matriz[i, j] + "\t");
            }
        }

        //Impressão da tabela transposta
        Console.WriteLine("");
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("");
            for (int j = 0; j < 2; j++)
            {
                Console.Write(transposta[i, j] + "\t");
            }
        }
        
    }
}