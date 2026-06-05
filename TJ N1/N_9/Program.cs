using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//9. Porcentaje de asistencia: Escribe un programa que solicite la cantidad total de días de
//clase y la cantidad de asistencias de un alumno para calcular su porcentaje de
//presencialidad

namespace N_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double clasesAsistidas, clasesTotales, porcentajeAsistencia;

            Console.Write("Ingrese la cantidad de clases asistidas: ");
            clasesAsistidas = double.Parse(Console.ReadLine());

            Console.Write("Ingrese la cantidad total de clases: ");
            clasesTotales = double.Parse(Console.ReadLine());

            porcentajeAsistencia = (clasesAsistidas / clasesTotales) * 100;

            Console.WriteLine($"Su asistencia es del {porcentajeAsistencia}%");
        }
    }
}