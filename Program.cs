
namespace Parouímpar;

public class Program
{
    public static void Main()
    {
        bool rodando = true;
        while (rodando)
        {
            Console.WriteLine("Bem-vindo a calculadora simples!");
            Console.WriteLine("\nDigite o 1° número");
            double num1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("\nDigite o 2° número");
            double num2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Qual operação gostaria de realizar?");
            Console.WriteLine("\n1 - Soma(+)");
            Console.WriteLine("2 - Subtração(-)");
            Console.WriteLine("3 - Multiplicação(*)");
            Console.WriteLine("4 - Divisão(/)");
            int tipoOperacao = Convert.ToInt32(Console.ReadLine());
            double result = 0;

            if (tipoOperacao == 1) //Adição
            {
                result = num1 + num2;
            }
            else if (tipoOperacao == 2)//Subtração
            {
                result = num1 - num2;
            }
            else if (tipoOperacao == 3)//Multiplicação
            {
                result = num1 * num2;
            }
            else if (tipoOperacao == 4)//Divisão
            {
                if (num2 != 0)
                {
                    result = num1 / num2;
                }
                else
                {
                     Console.WriteLine("Erro! Divisão por 0");
                }
            }
            else
            {
                Console.WriteLine("Operação inválida!");
            }
            Console.WriteLine("\nO resultado da operação é:" + result);

            Console.WriteLine("\nDeseja continuar utilizando a calculadora? (s/n)");
            string resposta = Console.ReadLine();

            if (resposta != "s")
            {
                rodando = false;
                Console.WriteLine("Obrigado por usar a calculadora");
            }

            else
            {

            }
        }

    }

}