using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//5 - Una plataforma de venta de pasajes (terrestres) desea realizar una aplicación web que
//permita realizar la venta de los mismos, para ello el dueño propone las siguientes reglas tratando
//de promover las ventas.
//• Si la cantidad de Pasajes es mayor a 3 y el importe total de la compra es mayor a 250.000,00 pesos,
//se aplicará un descuento del 11% sobre el total de la compra.
//• Si la cantidad de pasajes es mayor a 3 y el importe total de la compra es mayor a 500.000,00 pesos,
//se aplicará un descuento del 15% sobre el total de la compra.
//El programa debe solicitar que se ingrese:
//• cantidad de pasajes
//• importe pasaje (precio unitario)

namespace N_5
{
    internal class Program
    {
            static void Main()
            {
            int pasajes;
            double valorPasaje;
            double subtotal;
            double descuentoAplicado;
            double montoFinal;

            Console.Write("Cantidad de pasajes: ");
            pasajes = int.Parse(Console.ReadLine());

            Console.Write("Valor de cada pasaje: ");
            valorPasaje = double.Parse(Console.ReadLine());

            subtotal = pasajes * valorPasaje;
            descuentoAplicado = 0;

            if (pasajes > 3)
            {
                if (subtotal > 500000)
                    descuentoAplicado = subtotal * 0.15;
                else if (subtotal > 250000)
                    descuentoAplicado = subtotal * 0.11;
            }

            montoFinal = subtotal - descuentoAplicado;

            Console.WriteLine($"Subtotal: ${subtotal}");
            Console.WriteLine($"Descuento: ${descuentoAplicado}");
            Console.WriteLine($"Total a pagar: ${montoFinal}");
        }
    }
}
