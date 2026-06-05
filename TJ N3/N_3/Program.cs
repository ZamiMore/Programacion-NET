using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//3. Escribe un programa en C# que simule una calculadora. El programa solicitará al usuario dos números y
//la operación a realizar (+, -, \*, /, %). Utiliza la estructura `switch` para realizar la operación
//seleccionada. Además, Si el usuario ingresa una operación no válida, muestra un mensaje de error. Si
//intenta dividir por cero, también muestra un mensaje de error y evita la división.

namespace N_3
{
    internal class Program
    {
        static void Main()
        {
            double numeroA, numeroB;
            char operador;

            Console.Write("Ingrese el primer número: ");
            numeroA = double.Parse(Console.ReadLine());

            Console.Write("Ingrese el segundo número: ");
            numeroB = double.Parse(Console.ReadLine());

            Console.Write("Ingrese el operador (+,-,*,/,%): ");
            operador = char.Parse(Console.ReadLine());

            switch (operador)
            {
                case '+':
                    Console.WriteLine($"Resultado: {numeroA + numeroB}");
                    break;

                case '-':
                    Console.WriteLine($"Resultado: {numeroA - numeroB}");
                    break;

                case '*':
                    Console.WriteLine($"Resultado: {numeroA * numeroB}");
                    break;

                case '/':
                    if (numeroB != 0)
                        Console.WriteLine($"Resultado: {numeroA / numeroB}");
                    else
                        Console.WriteLine("No se puede dividir por cero.");
                    break;

                case '%':
                    if (numeroB != 0)
                        Console.WriteLine($"Resultado: {numeroA % numeroB}");
                    else
                        Console.WriteLine("No se puede calcular módulo con cero.");
                    break;

                default:
                    Console.WriteLine("Operación inválida.");
                    break;
            }
    }
}
