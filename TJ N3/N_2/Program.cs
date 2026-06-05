using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//2. El programa debe solicitar una letra que represente el tipo de vehículo: M(Motocicleta), A(Auto), C
//(Camión) u O(Ómnibus). Según la letra ingresada, debe imprimir el costo del peaje correspondiente.
//Asegúrate de manejar tanto mayúsculas como minúsculas 

namespace N_2
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Tipos de vehículos:");
            Console.WriteLine("M - Motocicleta");
            Console.WriteLine("A - Auto");
            Console.WriteLine("C - Camión");
            Console.WriteLine("O - Ómnibus");

            Console.Write("Ingrese una opción: ");
            char tipoVehiculo = char.ToUpper(Console.ReadKey().KeyChar);

            Console.WriteLine();

            switch (tipoVehiculo)
            {
                case 'M':
                    Console.WriteLine("Peaje a pagar: $500");
                    break;

                case 'A':
                    Console.WriteLine("Peaje a pagar: $1000");
                    break;

                case 'C':
                    Console.WriteLine("Peaje a pagar: $2500");
                    break;

                case 'O':
                    Console.WriteLine("Peaje a pagar: $2000");
                    break;

                default:
                    Console.WriteLine("Vehículo inválido.");
                    break;
            }
    }
}
