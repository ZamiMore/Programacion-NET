using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//5. Escribe un programa en C# que solicite al usuario ingresar 15 caracteres. Al terminar el ingreso de
//caracteres debe mostrar por pantalla la cantidad de vocales (a, e, i, o, u,) ingresadas y la cantidad de
//caracteres que no sean vocales.

namespace N_5
{
    internal class Program
    {
    
            static void Main()
            {
            int cantidadVocales = 0;
            int cantidadNoVocales = 0;

            string letrasVocales = "aeiouAEIOU";

            for (int contador = 1; contador <= 15; contador++)
            {
                Console.Write($"Ingrese el carácter {contador}: ");
                char letra = Console.ReadLine()[0];

                if (letrasVocales.Contains(letra))
                    cantidadVocales++;
                else
                    cantidadNoVocales++;
            }

            Console.WriteLine($"Total de vocales: {cantidadVocales}");
            Console.WriteLine($"Total de no vocales: {cantidadNoVocales}");
        }
    }
}
