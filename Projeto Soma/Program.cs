using System;
using System.Collections.Generic;
using System.Linq; 
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Soma
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //1 Passo - Declarar as variaveis
            float numero1, numero2, total;
            string nome;


            Console.WriteLine("Projeto Soma");

            Console.WriteLine("digite o seu nome:");
            nome = Console.ReadLine();

            Console.WriteLine("digite o primeiro numero:");
            numero1 = float.Parse(Console.ReadLine());

            Console.WriteLine("digite o segundo numero:");
            numero2 = float.Parse(Console.ReadLine());

            //2ª Etepa - Processamento
            // + -> soma; - -> Subtração
            // * -> Multiplicação; / -> Divisão
            total = numero1 + numero2;

            //3ª Etaoa - Saída Exibir os valores
            Console.WriteLine("Olá" + nome + " o resultado é:" + total);








            Console.WriteLine("Pressione <ENTER> para Continuar");
            Console.ReadKey();
        }
    }
}
