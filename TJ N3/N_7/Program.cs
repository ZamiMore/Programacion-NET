using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//7. Escribe un programa para calcular la suma de los primeros N números naturales, donde N es un
//número entero ingresado por el usuario. El programa deberá solicitar al usuario ingresar el valor de N y
//luego calcular la suma de los números desde 1 hasta N, ambos inclusive.

namespace N_7
{
    internal class Program
    {
        static void Main()
        {
            int limite;
            int acumulador = 0;

            Console.Write("Ingrese hasta qué número desea sumar: ");
            limite = int.Parse(Console.ReadLine());

            for (int contador = 1; contador <= limite; contador++)
            {
                acumulador += contador;
            }

            Console.WriteLine($"La suma total es: {acumulador}");
        }
    }
}
