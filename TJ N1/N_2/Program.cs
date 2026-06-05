using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//2. Volumen de una caja: Escribe un programa que solicite el largo, el ancho y el alto de
//una caja rectangular para calcular su volumen (V=largo∗ancho∗alto)

namespace N_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double largoCaja, anchoCaja, altoCaja, volumenCaja;

            Console.Write("Ingrese el largo: ");
            largoCaja = double.Parse(Console.ReadLine());

            Console.Write("Ingrese el ancho: ");
            anchoCaja = double.Parse(Console.ReadLine());

            Console.Write("Ingrese el alto: ");
            altoCaja = double.Parse(Console.ReadLine());

            volumenCaja = largoCaja * anchoCaja * altoCaja;

            Console.WriteLine($"El volumen de la caja es: {volumenCaja}");

        }

    }
}
