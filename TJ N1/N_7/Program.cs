using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//7. Perímetro de un círculo: Escribe un programa que solicite el radio de un círculo y
//calcule su perímetro (longitud) usando la fórmula P=2∗π∗r

namespace N_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double radio, diametro, perimetro;

            Console.Write("Ingrese el radio del círculo: ");
            radio = double.Parse(Console.ReadLine());

            diametro = radio * 2;
            perimetro = Math.PI * diametro;

            Console.WriteLine($"El perímetro del círculo es: {perimetro}");

        }
    }
}

