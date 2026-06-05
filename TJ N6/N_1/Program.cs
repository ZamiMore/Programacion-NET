using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//1.Crear una función CalcularPotencia que reciba dos números enteros (base y exponente) y devuelva el
//resultado de elevar la base al exponente.

namespace N_1
{
    internal class Program
    {
        static int Potencia(int numeroBase, int potencia)
        {
            int resultadoFinal = 1;

            for (int contador = 1; contador <= potencia; contador++)
            {
                resultadoFinal *= numeroBase;
            }

            return resultadoFinal;
        }

        static void Main()
        {
            Console.Write("Ingrese la base: ");
            int numeroBase = int.Parse(Console.ReadLine());

            Console.Write("Ingrese el exponente: ");
            int potencia = int.Parse(Console.ReadLine());

            Console.WriteLine($"Resultado obtenido: {Potencia(numeroBase, potencia)}");
        }
    }
}
