using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//5) El programa debe permitir ingresar números enteros hasta que el usuario ingrese 0.
//Al finalizar, mostrar la cantidad de números positivos ingresados.
//Utilizar una estructura while.

namespace N_5
{
    internal class Program
    {
        static void Main()
        {
            int valorIngresado;
            int contadorPositivos = 0;

            Console.Write("Ingrese un número (0 para finalizar): ");
            valorIngresado = int.Parse(Console.ReadLine());

            while (valorIngresado != 0)
            {
                if (valorIngresado > 0)
                {
                    contadorPositivos++;
                }

                Console.Write("Ingrese otro número: ");
                valorIngresado = int.Parse(Console.ReadLine());
            }

            Console.WriteLine($"Cantidad de números positivos: {contadorPositivos}");
        }
    }
}
