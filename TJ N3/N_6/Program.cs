using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//6. Crea un programa que solicite al usuario ingresar 12 números enteros. Al finalizar el ingreso, el
//programa debe informar cuántos de los números ingresados eran pares y cuántos eran impares

namespace N_6
{
    internal class Program
    {
        static void Main()
        {
            int contadorPares = 0;
            int contadorImpares = 0;

            for (int i = 1; i <= 12; i++)
            {
                Console.Write($"Ingrese el número {i}: ");
                int numeroIngresado = int.Parse(Console.ReadLine());

                if (numeroIngresado % 2 == 0)
                    contadorPares++;
                else
                    contadorImpares++;
            }

            Console.WriteLine($"Cantidad de pares: {contadorPares}");
            Console.WriteLine($"Cantidad de impares: {contadorImpares}");

        }
    }
}

