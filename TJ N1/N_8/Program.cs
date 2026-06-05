using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//8. Promedio extendido: Escribe un programa que solicite al usuario ingresar cinco notas
//de exámenes y calcule el promedio final del estudiante

namespace N_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double promedio, n1, n2, n3, n4, n5;
            Console.WriteLine("ingrese sus 5 notas haci calculemos su promedio");
            n1 = double.Parse(Console.ReadLine());
            n2 = double.Parse(Console.ReadLine());
            n3 = double.Parse(Console.ReadLine());
            n4 = double.Parse(Console.ReadLine());
            n5 = double.Parse(Console.ReadLine());
            promedio = ((n1 + n2 + n3 + n4 + n5) / 5);
            Console.WriteLine($"El promedio de usted es {promedio}");
        }
    }
    }
}
