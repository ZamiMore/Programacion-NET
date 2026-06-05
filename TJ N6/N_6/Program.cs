using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//6. Crear un procedimiento ConvertirAMorse que reciba una cadena y muestre su equivalente en código
//Morse. Ejemplo: Texto: "SOS" su equivalente en código Morse: "... --- ..."

namespace N_6
{
    internal class Program
    {
        static void MostrarMorse(string mensaje)
        {
            Dictionary<char, string> codigoMorse = new Dictionary<char, string>()
            {
                {'A', ".-"},   {'B', "-..."},  {'C', "-.-."},
                {'D', "-.."},  {'E', "."},     {'F', "..-."},
                {'G', "--."},  {'H', "...."},  {'I', ".."},
                {'J', ".---"}, {'K', "-.-"},   {'L', ".-.."},
                {'M', "--"},   {'N', "-."},    {'O', "---"},
                {'P', ".--."}, {'Q', "--.-"},  {'R', ".-."},
                {'S', "..."},  {'T', "-"},     {'U', "..-"},
                {'V', "...-"}, {'W', ".--"},   {'X', "-..-"},
                {'Y', "-.--"}, {'Z', "--.."},

                {'1', ".----"}, {'2', "..---"}, {'3', "...--"},
                {'4', "....-"}, {'5', "....."}, {'6', "-...."},
                {'7', "--..."}, {'8', "---.."}, {'9', "----."},
                {'0', "-----"}
            };

            mensaje = mensaje.ToUpper();

            foreach (char caracter in mensaje)
            {
                if (codigoMorse.ContainsKey(caracter))
                {
                    Console.Write(codigoMorse[caracter] + " ");
                }
            }
        }

        static void Main()
        {
            Console.Write("Ingrese un mensaje: ");
            string mensaje = Console.ReadLine();

            Console.Write("Traducción Morse: ");
            MostrarMorse(mensaje);
        }
    }
}
