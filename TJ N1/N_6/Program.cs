using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//6. Cálculo de velocidad: Escribe un programa que solicite la distancia recorrida (en km) y
//el tiempo empleado (en horas) para calcular la velocidad promedio (v=d/t)

namespace N_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double kilometros, tiempo, velocidadPromedio;

            Console.Write("Ingrese la distancia recorrida en km: ");
            kilometros = double.Parse(Console.ReadLine());

            Console.Write("Ingrese el tiempo en horas: ");
            tiempo = double.Parse(Console.ReadLine());

            velocidadPromedio = kilometros / tiempo;

            Console.WriteLine($"La velocidad promedio fue de {velocidadPromedio} km/h");
        }
    }
}