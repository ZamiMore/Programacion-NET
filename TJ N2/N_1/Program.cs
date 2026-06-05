using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//1 - Ingrese un número y determine si es positivo o negativo usando una estructura condicional if/else y
//también resuelva el mismo problema utilizando un operador ternario.

namespace N_1
{
    internal class Program
    {
        static void Main()
        {
            int valor;

            Console.Write("Ingrese un valor entero: ");
            valor = int.Parse(Console.ReadLine());

            if (valor < 0)
                Console.WriteLine("El número ingresado es negativo.");
            else
                Console.WriteLine("El número ingresado es positivo.");

        }
    }
}