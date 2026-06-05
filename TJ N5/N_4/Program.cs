using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//4) Realice un programa que recorra los números del 1 al 100. Debe mostrar por pantalla solo aquellos
//números que sean pares y al mismo tiempo sean múltiplos de 7.

namespace N_4
{
    internal class Program
    {
        static void Main()
        {
            for (int numero = 1; numero <= 100; numero++)
            {
                if (numero % 14 == 0)
                {
                    Console.WriteLine(numero);
                }
            }
        }
    }
}
