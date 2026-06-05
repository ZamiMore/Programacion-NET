using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//3. Conversión de moneda inversa: Escribe un programa que solicite una cantidad en
//pesos argentinos y el tipo de cambio actual para convertirlo a dólares

namespace N_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double pesos, dolares;
            double cotizacion = 1400;

            Console.Write("Ingrese la cantidad de pesos: ");
            pesos = double.Parse(Console.ReadLine());

            dolares = pesos / cotizacion;

            Console.WriteLine($"Equivale a {dolares} dólares.");
        }
    }
}
