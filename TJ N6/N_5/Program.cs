using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//5. Crea un programa que tenga una función llamada Convertir que reciba dos valores, el primero es el valor a
//convertir y el segundo la unidad a la que quiere convertir. Las opciones deben ser: (1) Kilómetros a millas,
//(2) Celsius a Fahrenheit, (3) Kilogramos a libras.

namespace N_5
{
    internal class Program
    {
        static double RealizarConversion(double dato, int tipoConversion)
        {
            if (tipoConversion == 1)
                return dato * 0.621371;

            if (tipoConversion == 2)
                return (dato * 9 / 5) + 32;

            if (tipoConversion == 3)
                return dato * 2.20462;

            return 0;
        }

        static void Main()
        {
            Console.WriteLine("1 - Kilómetros a Millas");
            Console.WriteLine("2 - Celsius a Fahrenheit");
            Console.WriteLine("3 - Kilogramos a Libras");

            Console.Write("Seleccione una opción: ");
            int opcionElegida = int.Parse(Console.ReadLine());

            Console.Write("Ingrese el valor: ");
            double dato = double.Parse(Console.ReadLine());

            Console.WriteLine($"Resultado: {RealizarConversion(dato, opcionElegida)}");
        }
    }
}
