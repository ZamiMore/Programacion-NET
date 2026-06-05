using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//1.Escribe un programa que solicite al usuario ingresar su edad y valide que esté en el rango de 1 a 120 años. Si
//la edad no es válida, el programa continuará pidiéndola hasta que se ingrese un valor correcto.

namespace N_1
{
    internal class Program
    {
        static void Main()
        {
            int edadUsuario;

            do
            {
                Console.Write("Ingrese una edad válida (1 a 120): ");
                edadUsuario = int.Parse(Console.ReadLine());

                if (edadUsuario <= 0 || edadUsuario > 120)
                    Console.WriteLine("Dato incorrecto.");
            }
            while (edadUsuario <= 0 || edadUsuario > 120);

            Console.WriteLine($"Edad guardada: {edadUsuario}");
        }
    }
}
