using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace N_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int limiteMaximo;
            int valorIngresado;
            int acumulado = 0;

            Console.Write("Ingrese el límite: ");
            limiteMaximo = int.Parse(Console.ReadLine());

            while (acumulado < limiteMaximo)
            {
                Console.Write("Ingrese un valor: ");
                valorIngresado = int.Parse(Console.ReadLine());

                acumulado += valorIngresado;
            }

            Console.WriteLine($"La suma acumulada es: {acumulado}");
        }
    }
}
