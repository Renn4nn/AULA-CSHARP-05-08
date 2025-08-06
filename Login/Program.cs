class Program
{
    public static void Main(string[] args)
    {
        string login = "Renan Vieira";
        string senha = "12345@";

        while (true)
        {
            Console.WriteLine("Informe o login: ");
            string inputLogin = Console.ReadLine();
            Console.WriteLine("Informe a senha: ");
            string inputSenha = Console.ReadLine();

            if (inputLogin == login && inputSenha == senha)
            {
                Console.WriteLine("Seja bem vindo!");
                break;
            }
            else
            {
                Console.WriteLine("Login ou senha incorreto!");
            }
        }
    }
}