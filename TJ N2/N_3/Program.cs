using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//3 - Un comercio que vende bolsas de alimentos para mascotas trabaja y comercializa únicamente con tres
//grandes marcas de alimentos para perros lo que le permite trabajar con descuentos muy interesantes para
//sus clientes. Las marcas con las que trabaja son:

//Catálogo de Alimentos
//Código Descripción Precio Unitario Cantidad =>5 y cantidad <= 10 Cantidad =>11
//1 Dogui x 21 kg $38.000,00 $ 36.000,00 $ 34.000,00
//2 Tiernitos x 21kg $31.000,00 $ 29.000,00 $ 27.000,00
//3 Dogpro x 21 kg $46.000,00 $ 44.000,00 $ 42.000,00

//Realice un programa que permita ingresar el código del producto y la cantidad de bolsas a comprar y que
//solo determine el importe total a pagar.

namespace N_3
{
    internal class Program
    {
        static void Main()
        {
            int producto, cantidad;
            double precio = 0;
            string descripcion = "";

            Console.WriteLine("Seleccione el producto:");
            Console.WriteLine("1 - Dogui 21kg");
            Console.WriteLine("2 - Tiernitos 21kg");
            Console.WriteLine("3 - Dogpro 21kg");

            producto = int.Parse(Console.ReadLine());

            Console.Write("Ingrese la cantidad a comprar: ");
            cantidad = int.Parse(Console.ReadLine());

            if (producto == 1)
            {
                descripcion = "Dogui 21kg";

                if (cantidad > 10)
                    precio = 34000;
                else if (cantidad > 5)
                    precio = 36000;
                else
                    precio = 38000;
            }

            if (producto == 2)
            {
                descripcion = "Tiernitos 21kg";

                if (cantidad > 10)
                    precio = 27000;
                else if (cantidad > 5)
                    precio = 29000;
                else
                    precio = 31000;
            }

            if (producto == 3)
            {
                descripcion = "Dogpro 21kg";

                if (cantidad > 10)
                    precio = 42000;
                else if (cantidad > 5)
                    precio = 44000;
                else
                    precio = 46000;
            }

            double importeTotal = precio * cantidad;

            Console.WriteLine($"Producto: {descripcion}");
            Console.WriteLine($"Precio por unidad: ${precio}");
            Console.WriteLine($"Total de la compra: ${importeTotal}");
        }
    }
}