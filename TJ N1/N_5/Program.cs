using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//5. Conversión de tiempo: Escribe un programa que solicite una cantidad de horas y
//calcule su equivalente total en minutos y en segundos

namespace N_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int horas, minutos, segundos;

            Console.Write("Ingrese la cantidad de horas: ");
            horas = int.Parse(Console.ReadLine());

            minutos = horas * 60;
            segundos = horas * 3600;

            Console.WriteLine($"{horas} horas equivalen a {minutos} minutos.");
            Console.WriteLine($"{horas} horas equivalen a {segundos} segundos.");
        }
    }
}

