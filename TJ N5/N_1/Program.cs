using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//1) Realice un programa que muestre todos los números pares entre 1 y 50.

namespace N_1
{
    internal class Program
    {
        static void Main()
        {
            for (int numero = 2; numero <= 50; numero += 2)
            {
                Console.WriteLine(numero);
            }
        }
    }
}
