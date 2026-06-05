using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//4. Desarrolla un programa para registrar productos en un inventario. El usuario ingresará:
//a.Nombre del producto
//b. Precio (validar que sea > 0)
//c. Cantidad (validar que sea ≥ 0)
//d. El programa debe mostrar el valor total (precio * cantidad) por producto y acumular el valor total del
//inventario. Finaliza cuando el nombre del producto esté vacío.

namespace N_4
{
    internal class Program
    {
        static void Main()
        {
            string articulo;
            double costo;
            int stock;
            double totalGeneral = 0;

            do
            {
                Console.Write("Nombre del artículo: ");
                articulo = Console.ReadLine();

                if (articulo == "")
                    break;

                do
                {
                    Console.Write("Precio unitario: ");
                    costo = double.Parse(Console.ReadLine());
                }
                while (costo <= 0);

                do
                {
                    Console.Write("Cantidad disponible: ");
                    stock = int.Parse(Console.ReadLine());
                }
                while (stock < 0);

                double subtotal = costo * stock;

                Console.WriteLine($"Valor del producto: ${subtotal}");

                totalGeneral += subtotal;

            } while (true);

            Console.WriteLine($"Valor total del inventario: ${totalGeneral}");
        }
    }
}
