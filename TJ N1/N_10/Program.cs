using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//10.Cálculo de IVA: Escribe un programa que solicite el precio neto de un producto y
//calcule el monto del IVA (21%) y el precio total final.

namespace N_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const double IVA = 0.21;

            double precioBase, impuesto, total;

            Console.Write("Ingrese el precio del producto: ");
            precioBase = double.Parse(Console.ReadLine());

            impuesto = precioBase * IVA;
            total = precioBase + impuesto;

            Console.WriteLine($"IVA: ${impuesto}");
            Console.WriteLine($"Precio final: ${total}");

        }
    }
}
