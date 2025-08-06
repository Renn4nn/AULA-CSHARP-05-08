class Program
{
    public static void Main(string[] args)
    {
        string texto = "\n1 - exemplo IF \n2 - Exemplo FOREACH \n3 - Sair";
        int option = 0;

        do
        {
            Console.WriteLine(texto + " \nDigite a opção: ");
            option = int.Parse(Console.ReadLine());

            switch (option)
            {
                case 1:
                    //verificar se o usuario tem 18 anos ou mais e esta acompanhado por 4 pessoas
                    Console.WriteLine("Digite sua idade");
                    int idade = int.Parse(Console.ReadLine());
                    Console.WriteLine("Quantos acompanhates voce tem ?");
                    int pessoas = int.Parse(Console.ReadLine());

                    if (idade >= 18 && pessoas == 4)
                    {
                        Console.WriteLine("Acesso Liberado!");
                    }
                    else
                    {
                        Console.WriteLine("Acesso Negado");
                    }
                    break;
                case 2:
                    Console.WriteLine("Digite o limete da sequencia de fib: ");
                    int qut = int.Parse(Console.ReadLine());
                    List<int> fibNumbers = new() { 0, 1 };

                    for (int i = 2; i < qut; i++)
                    {
                        int numbers = fibNumbers[i - 1] + fibNumbers[i - 2];
                        fibNumbers.Add(numbers);
                    }

                    foreach (int num in fibNumbers)
                    {
                        Console.Write(num + " - ");
                    }
                    break;
            }

        } while (option != 0);
    }
}