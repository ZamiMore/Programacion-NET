using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//6) Escriba un programa que permita ingresar números hasta que el usuario ingrese 0.
//El programa debe mostrar cuál fue el número mayor ingresado.

namespace N_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int dato;
            int numeroMayor = int.MinValue;

            Console.Write("Ingrese un número (0 para terminar): ");
            dato = int.Parse(Console.ReadLine());

            while (dato != 0)
            {
                if (dato > numeroMayor)
                {
                    numeroMayor = dato;
                }

                Console.Write("Ingrese otro número: ");
                dato = int.Parse(Console.ReadLine());
            }

            Console.WriteLine($"El número más grande ingresado fue: {numeroMayor}");
        }
    }
}
