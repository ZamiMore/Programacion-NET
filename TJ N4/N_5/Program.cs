using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//5. El programa genera un número aleatorio entre 1 y 50. El usuario debe adivinarlo, pero ahora:
//• El programa da pistas ("frío", "tibio" o "caliente") según cuán cerca esté el intento del número
//secreto.
//• Limita a 5 intentos máximo. Muestra si perdió al acabarse los intentos.

namespace N_5
{
    internal class Program
    {
        static void Main()
        {
            Random aleatorio = new Random();

            int numeroOculto = aleatorio.Next(1, 51);
            int respuesta = 0;
            int contadorIntentos = 0;

            while (contadorIntentos < 5)
            {
                Console.Write("Adivine el número entre 1 y 50: ");
                respuesta = int.Parse(Console.ReadLine());

                contadorIntentos++;

                if (respuesta == numeroOculto)
                {
                    Console.WriteLine("¡Correcto! Ganaste.");
                    break;
                }

                int distancia = Math.Abs(numeroOculto - respuesta);

                if (distancia <= 5)
                    Console.WriteLine("Muy cerca.");
                else if (distancia <= 15)
                    Console.WriteLine("Más o menos cerca.");
                else
                    Console.WriteLine("Lejos.");
            }

            if (contadorIntentos == 5 && respuesta != numeroOculto)
            {
                Console.WriteLine($"Perdiste. El número era {numeroOculto}");
            }
        }
    }
}
