using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//1.Crea un programa que permita al usuario elegir mediante un menú numérico (1-4) qué conversión
//desea realizar:
//a.Centímetros a Pulgadas.
//b.Kilómetros a Millas.
//c. Kilogramos a Libras.
//d. Celsius a Fahrenheit.
//Utiliza un switch para procesar la opción y mostrar un mensaje de error si la opción no es válida

namespace N_1
{
    internal class Program
    {
            static void Main()
            {
            Console.WriteLine("=== MENÚ DE CONVERSIONES ===");
            Console.WriteLine("1 - Centímetros a Pulgadas");
            Console.WriteLine("2 - Kilómetros a Millas");
            Console.WriteLine("3 - Kilogramos a Libras");
            Console.WriteLine("4 - Celsius a Fahrenheit");

            Console.Write("Seleccione una opción: ");
            int seleccion = int.Parse(Console.ReadLine());

            switch (seleccion)
            {
                case 1:
                    Console.Write("Ingrese los centímetros: ");
                    double centimetros = double.Parse(Console.ReadLine());
                    Console.WriteLine($"Resultado: {centimetros / 2.54} pulgadas");
                    break;

                case 2:
                    Console.Write("Ingrese los kilómetros: ");
                    double kilometros = double.Parse(Console.ReadLine());
                    Console.WriteLine($"Resultado: {kilometros * 0.621371} millas");
                    break;

                case 3:
                    Console.Write("Ingrese los kilogramos: ");
                    double kilos = double.Parse(Console.ReadLine());
                    Console.WriteLine($"Resultado: {kilos * 2.2046} libras");
                    break;

                case 4:
                    Console.Write("Ingrese los grados Celsius: ");
                    double celsius = double.Parse(Console.ReadLine());
                    Console.WriteLine($"Resultado: {(celsius * 1.8) + 32} °F");
                    break;

                default:
                    Console.WriteLine("Opción incorrecta.");
                    break;
            }
    }
}
