using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//1.Área de un triángulo: Escribe un programa que solicite la base y la altura de un
//triángulo y calcule su área utilizando la fórmula A=(base∗altura)/2

namespace N_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double baseTriangulo, altura, area;

            Console.Write("Ingrese la base: ");
            baseTriangulo = double.Parse(Console.ReadLine());

            Console.Write("Ingrese la altura: ");
            altura = double.Parse(Console.ReadLine());

            area = (baseTriangulo * altura) / 2;

            Console.WriteLine($"El área del triángulo es: {area}");
        }
    }
}
