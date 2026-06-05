using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//3. Crea un programa que solicite al usuario dos números (inicio y fin) y muestre todos los números primos
//dentro de ese rango. Validar que el número de inicio sea menor al de fin.

namespace N_3
{
    internal class Program
    {
        static void Main()
        {
            int desde, hasta;

            Console.Write("Ingrese el valor inicial: ");
            desde = int.Parse(Console.ReadLine());

            Console.Write("Ingrese el valor final: ");
            hasta = int.Parse(Console.ReadLine());

            if (desde >= hasta)
            {
                Console.WriteLine("Rango incorrecto.");
            }
            else
            {
                for (int numero = desde; numero <= hasta; numero++)
                {
                    bool primo = true;

                    if (numero < 2)
                        primo = false;

                    for (int divisor = 2; divisor < numero; divisor++)
                    {
                        if (numero % divisor == 0)
                        {
                            primo = false;
                            break;
                        }
                    }

                    if (primo)
                        Console.WriteLine(numero);
                }
            }
        }
    }
}