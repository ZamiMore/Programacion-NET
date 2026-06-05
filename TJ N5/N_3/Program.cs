using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//3) Escriba un programa que muestre los números del 100 al 0, pero con un decremento de 5 en 5 (100, 95,
//90...). Además, el programa no debe mostrar los números que sean múltiplos de 3.

namespace N_3
{
    internal class Program
    {
        static void Main()
        {
            for (int valor = 100; valor >= 0; valor -= 5)
            {
                if (valor % 3 != 0)
                {
                    Console.WriteLine(valor);
                }
            }
        }
    }
}
