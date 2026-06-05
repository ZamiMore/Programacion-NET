using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//2 - Realizar un programa que permita introducir un valor (X) y determinar si el mismo es PAR ó IMPAR.

namespace N_2
{
    internal class Program
    {
        static void Main()
        {
            int numero;

            Console.Write("Ingrese un número entero: ");
            numero = int.Parse(Console.ReadLine());

            if (numero % 2 != 0)
                Console.WriteLine("El número es impar");
            else
                Console.WriteLine("El número es par");
        }
    }
}
