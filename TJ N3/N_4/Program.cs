using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//4. Escribir un programa que calcule el cuadrado de los 9 primeros números naturales e imprima por
//pantalla el número seguido de su cuadrado. Ejemplo: “2 elevado al cuadrado es igual a 4”, y así
//sucesivamente.

namespace N_4
{
    internal class Program
    {
        static void Main()
        {
            for (int numero = 1; numero <= 9; numero++)
            {
                Console.WriteLine($"El cuadrado de {numero} es {numero * numero}");
            }
        }
    }
}
