using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//1 - Ingrese un número y determine si es positivo o negativo usando una estructura condicional if/else y
//también resuelva el mismo problema utilizando un operador ternario.

namespace N_1._2
{
    internal class Program
    {
        static void Main()
        {
            Console.Write("Escriba un número: ");
            int numero = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(numero < 0 ? "Número negativo" : "Número positivo");
        }
    }
}
