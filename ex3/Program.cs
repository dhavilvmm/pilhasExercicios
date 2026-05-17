using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Stack<int> operandos = new Stack<int>();
        Stack<char> operadores = new Stack<char>();

        Console.Write("Digite a expressão: ");
        string[] tokens = Console.ReadLine().Split(' ');

        foreach (string token in tokens)
        {
            if (int.TryParse(token, out int numero))
            {
                operandos.Push(numero);
            }
            else
            {
                char op = token[0];

                while (operadores.Count > 0 &&
                       Precedencia(operadores.Peek()) >= Precedencia(op))
                {
                    ResolverTopo(operandos, operadores);
                }

                operadores.Push(op);
            }
        }

        while (operadores.Count > 0)
        {
            ResolverTopo(operandos, operadores);
        }

        Console.WriteLine("Resultado: " + operandos.Pop());
    }

    static int Precedencia(char op)
    {
        if (op == '+' || op == '-')
            return 1;

        if (op == '*' || op == '/')
            return 2;

        return 0;
    }

    static void ResolverTopo(Stack<int> operandos, Stack<char> operadores)
    {
        int b = operandos.Pop();
        int a = operandos.Pop();

        char op = operadores.Pop();

        int resultado = 0;

        switch (op)
        {
            case '+':
                resultado = a + b;
                break;

            case '-':
                resultado = a - b;
                break;

            case '*':
                resultado = a * b;
                break;

            case '/':
                resultado = a / b;
                break;
        }

        operandos.Push(resultado);
    }
}