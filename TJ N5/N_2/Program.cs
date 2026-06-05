using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//2) Escriba un programa que solicite al usuario un número N y calcule la suma de todos los números desde 1
//hasta N.

namespace N_2
{
    internal class Program
    {
        static void Main()
        {
            int limite;
            int acumulador = 0;

            Console.Write("Ingrese el valor límite: ");
            limite = int.Parse(Console.ReadLine());

            for (int contador = 1; contador <= limite; contador++)
            {
                acumulador += contador;
            }

            Console.WriteLine($"Resultado de la suma: {acumulador}");
        }
    }
}
