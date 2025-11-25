using System;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== GERADOR DE SENHAS ===\n");
            Console.WriteLine("1 - Gerar senha fraca (apenas letras)");
            Console.WriteLine("2 - Gerar senha média (letras + números)");
            Console.WriteLine("3 - Gerar senha forte (letras + números + símbolos)");
            Console.WriteLine("4 - Sair\n");
            Console.Write("Escolha uma opção: ");

            string opcao = Console.ReadLine();

            if (opcao == "4") break;

            Console.Write("\nDigite o tamanho da senha: ");
            int tamanho;

            if (!int.TryParse(Console.ReadLine(), out tamanho) || tamanho < 4)
            {
                Console.WriteLine("❌ Tamanho inválido! (mínimo 4)");
                Console.ReadKey();
                continue;
            }

            string senha = "";

            switch (opcao)
            {
                case "1":
                    senha = GerarSenha(tamanho, letras: true, numeros: false, simbolos: false);
                    break;

                case "2":
                    senha = GerarSenha(tamanho, letras: true, numeros: true, simbolos: false);
                    break;

                case "3":
                    senha = GerarSenha(tamanho, letras: true, numeros: true, simbolos: true);
                    break;

                default:
                    Console.WriteLine("❌ Opção inválida!");
                    Console.ReadKey();
                    continue;
            }

            Console.WriteLine($"\n🔐 Senha gerada: {senha}");
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }

    static string GerarSenha(int tamanho, bool letras, bool numeros, bool simbolos)
    {
        string letrasChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
        string numerosChars = "0123456789";
        string simbolosChars = "!@#$%^&*()-_=+[]{};:,.<>/?";

        StringBuilder conjunto = new StringBuilder();

        if (letras) conjunto.Append(letrasChars);
        if (numeros) conjunto.Append(numerosChars);
        if (simbolos) conjunto.Append(simbolosChars);

        Random rnd = new Random();
        StringBuilder senha = new StringBuilder();

        for (int i = 0; i < tamanho; i++)
        {
            senha.Append(conjunto[rnd.Next(conjunto.Length)]);
        }

        return senha.ToString();
    }
}
