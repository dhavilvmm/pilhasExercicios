using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Stack<string> anteriores = new Stack<string>();
        Stack<string> seguintes = new Stack<string>();

        string paginaAtual = "Home";

        int opcao;

        do
        {
            Console.WriteLine("\n--- HISTÓRICO DO BROWSER ---");
            Console.WriteLine("Página atual: " + paginaAtual);

            Console.WriteLine("\n1 - Visitar nova URL");
            Console.WriteLine("2 - Voltar");
            Console.WriteLine("3 - Avançar");
            Console.WriteLine("4 - Exibir página atual");
            Console.WriteLine("0 - Sair");

            Console.Write("Escolha: ");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    Console.Write("Digite a URL: ");
                    string novaURL = Console.ReadLine();

                    anteriores.Push(paginaAtual);

                    paginaAtual = novaURL;

                    seguintes.Clear();

                    Console.WriteLine("Nova página visitada!");
                    break;

                case 2:
                    if (anteriores.Count > 0)
                    {
                        seguintes.Push(paginaAtual);

                        paginaAtual = anteriores.Pop();

                        Console.WriteLine("Voltou para: " + paginaAtual);
                    }
                    else
                    {
                        Console.WriteLine("Não há páginas anteriores.");
                    }
                    break;

                case 3:
                    if (seguintes.Count > 0)
                    {
                        anteriores.Push(paginaAtual);

                        paginaAtual = seguintes.Pop();

                        Console.WriteLine("Avançou para: " + paginaAtual);
                    }
                    else
                    {
                        Console.WriteLine("Não há páginas para avançar.");
                    }
                    break;

                case 4:
                    Console.WriteLine("Página atual: " + paginaAtual);
                    break;

                case 0:
                    Console.WriteLine("Programa encerrado.");
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }

        } while (opcao != 0);
    }
}