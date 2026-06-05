using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//4 - Realizar un programa que permita ingresar la edad de una persona y determine si es niño (0 a 12 años),
//adolescente (13 a 17 años), adulto (18 a 64 años), adulto mayor (más de 64 años).

namespace N_4
{
    internal class Program
    {
        static void Main()
        {
            int edadPersona;

            Console.Write("Ingrese la edad: ");
            edadPersona = int.Parse(Console.ReadLine());

            if (edadPersona < 13)
                Console.WriteLine("Niño");
            else if (edadPersona < 18)
                Console.WriteLine("Adolescente");
            else if (edadPersona < 65)
                Console.WriteLine("Adulto");
            else
                Console.WriteLine("Adulto mayor");
        }
    }
}
