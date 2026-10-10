using System;

namespace MyApp
{
    public class Program
    {

        public static void AdicionarNumero(int numero, List<int> lista)
        {

            lista.Add(numero);
        }

        public static int ConverterParaInteiro(string? input, out int resultado)
        {
            while (true)
            {
            if (int.TryParse(input, out resultado))
            {
                return resultado;
                
            }
            
            Console.Clear();
            Console.Write("Digite um número inteiro válido: ");
            input = Console.ReadLine();
            }
            
        }

        public static int SomarNumeros(List<int> lista)
        {
            int soma = 0;
            foreach (int n in lista)
            {
                soma += n;
            }
            return soma;
        }
        public static int NumerosPares(List<int> lista)
        {
            int count = 0;
            foreach (int numero in lista)
            {
                if (numero % 2 == 0)
                {
                    count++;
                }
            }
            return count;
        }

        public static int NumerosImpares(List<int> lista)
        {
            int count = 0;
            foreach (int numero in lista)
            {
                if (numero % 2 != 0)
                {
                    count++;
                }
            }
            return count;
        }





        static void Main(string[] args)
        {
             List<int> lista = new List<int>();

            Console.Write("Digite cinco números inteiros! n/ Clique em qualquer tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
            Console.Write("Primeiro número: ");
            string? numero1 = Console.ReadLine();
            int num1 = ConverterParaInteiro(numero1, out int n1);
            AdicionarNumero(num1, lista);
            Console.Clear();
            Console.Write("Segundo número: ");
            string? numero2 = Console.ReadLine();
            int num2 = ConverterParaInteiro(numero2, out int n2);
            AdicionarNumero(num2, lista);
            Console.Clear();
            Console.Write("Terceiro número: ");
            string? numero3 = Console.ReadLine();
            int num3 = ConverterParaInteiro(numero3, out int n3);
            AdicionarNumero(num3, lista);
            Console.Clear();
            Console.Write("Quarto número: ");
            string? numero4 = Console.ReadLine();
            int num4 = ConverterParaInteiro(numero4, out int n4);
            AdicionarNumero(num4, lista);
            Console.Clear();
            Console.Write("Quinto número: ");
            string? numero5 = Console.ReadLine();
            int num5 = ConverterParaInteiro(numero5, out int n5);
            AdicionarNumero(num5, lista);
            Console.Clear();


            int soma = SomarNumeros(lista);
            int pares = NumerosPares(lista);
            int impares = NumerosImpares(lista);

            Console.WriteLine($"Os números digitados foram: {string.Join(", ", lista)}");
            Console.WriteLine($"A soma dos números digitados é: {soma}");
            Console.WriteLine($"A quantidade de números pares digitados é: {pares}");
            Console.WriteLine($"A quantidade de números ímpares digitados é: {impares}");

        }
    }
}