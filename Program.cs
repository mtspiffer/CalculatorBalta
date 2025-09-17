using System;

namespace Calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Menu();
        }

        static void Menu()
        {
            Console.Clear();

            Console.WriteLine("=================================");

            Console.WriteLine("Escolha uma opção: ");
            Console.WriteLine("1 - Soma");
            Console.WriteLine("2 - Subtração");
            Console.WriteLine("3 - Divisão");
            Console.WriteLine("4 - Multiplicação");
            Console.WriteLine("0 - Sair");

            Console.WriteLine("=================================");
            short opc = short.Parse(Console.ReadLine());

            switch (opc)
            {
                case 1: Soma(); break;
                case 2: Subtracao(); break;
                case 3: Divisao(); break;
                case 4: Multiplicacao(); break;
                case 0: Console.Clear(); Console.WriteLine("Obrigado por usar minha calculadora!!"); System.Environment.Exit(0); break;
                default: Menu(); break;
            }
        }

        static void Soma()
        {
            Console.Clear();

            Console.WriteLine("Primeiro valor: ");
            double valor1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Segundo Valor:");
            double valor2 = double.Parse(Console.ReadLine());

            Console.WriteLine("");

            double resultado = valor1 + valor2;
            // Console.WriteLine("O resultado da soma é " + resultado);
            Console.WriteLine($"O resultado da soma é {resultado}");
            //Console.WriteLine($"O resultado da soma é {valor1 + valor2}");
            //Console.WriteLine("O resultado da soma é " + (valor1 + valor2));
            //Console.WriteLine("O resultado da soma é " + valor1 + valor2);
            Console.ReadKey();
            Menu();
        }

        static void Subtracao()
        {
            Console.Clear();

            Console.WriteLine("Primeiro valor: ");
            double valor1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Segundo Valor:");
            double valor2 = double.Parse(Console.ReadLine());

            Console.WriteLine("");

            double resultado = valor1 - valor2;

            Console.WriteLine($"O resultado da subtração é {resultado}");
            Console.ReadKey();
            Menu();
        }

        static void Divisao()
        {
            Console.Clear();

            Console.WriteLine("Primeiro valor:");
            double valor1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Segundo valor");
            double valor2 = double.Parse(Console.ReadLine());

            Console.WriteLine("");

            double resultado = valor1 / valor2;
            Console.WriteLine($"O resultado da divisão é {resultado}");

            Console.ReadKey();
            Menu();
        }

        static void Multiplicacao()
        {
            Console.Clear();

            Console.WriteLine("Primeiro valor:");
            double valor1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Segundo valor:");
            double valor2 = double.Parse(Console.ReadLine());

            Console.WriteLine("");

            double resultado = valor1 * valor2;
            Console.WriteLine("o resultado da multiplicação é: " + (valor1 * valor2));
            Console.ReadKey();
            Menu();
        }
    }
}