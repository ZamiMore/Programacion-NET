using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//4. Genera una funcione que calcule el IVA de un producto. La función reside dos parámetros uno el
//precio del producto y el segundo parámetro el tipo de IVA (21% General, 10.5% reducida, 27%
//aumentada). La función deberá retornar el precio + IVA.

namespace N_4
{
    internal class Program
    {
        static double ObtenerPrecioFinal(double importe, int categoriaIVA)
        {
            double porcentaje = 0;

            if (categoriaIVA == 1)
                porcentaje = 0.21;
            else if (categoriaIVA == 2)
                porcentaje = 0.105;
            else if (categoriaIVA == 3)
                porcentaje = 0.27;

            return importe + (importe * porcentaje);
        }

        static void Main()
        {
            Console.Write("Ingrese el precio del producto: ");
            double importe = double.Parse(Console.ReadLine());

            Console.WriteLine("1 - IVA General (21%)");
            Console.WriteLine("2 - IVA Reducido (10.5%)");
            Console.WriteLine("3 - IVA Aumentado (27%)");

            Console.Write("Seleccione una categoría: ");
            int categoria = int.Parse(Console.ReadLine());

            Console.WriteLine($"Precio final: ${ObtenerPrecioFinal(importe, categoria)}");
        }
    }
}

