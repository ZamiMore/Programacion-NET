using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//2. Desarrolla un programa que pida al usuario ingresar números enteros positivos. El programa debe sumar
//todos los dígitos de cada número ingresado y mostrar el resultado. La ejecución terminará cuando se ingrese
//el número 0.

namespace N_2
{
    internal class Program
    {
        static void Main()
        {
            int numero;

            Console.WriteLine("Ingrese un número positivo.");
            Console.WriteLine("Para finalizar escriba 0.");

            numero = int.Parse(Console.ReadLine());

            while (numero != 0)
            {
                int acumulador = 0;
                int auxiliar = numero;

                while (auxiliar > 0)
                {
                    acumulador += auxiliar % 10;
                    auxiliar /= 10;
                }

                Console.WriteLine($"La suma de sus dígitos es: {acumulador}");

                numero = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Programa finalizado.");
        }
    }
}
