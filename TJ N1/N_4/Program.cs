using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//4. Descuento en tienda: Escribe un programa que solicite el precio de un artículo y
//calcule el precio final tras aplicar un descuento del 15%

namespace N_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double precioOriginal, montoDescuento, precioFinal;

            Console.Write("Ingrese el precio del producto: ");
            precioOriginal = double.Parse(Console.ReadLine());

            montoDescuento = precioOriginal * 0.15;
            precioFinal = precioOriginal - montoDescuento;

            Console.WriteLine($"Descuento aplicado: ${montoDescuento}");
            Console.WriteLine($"Precio final: ${precioFinal}");
        }
    }
}
