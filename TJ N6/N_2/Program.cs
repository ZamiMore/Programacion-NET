using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//2. Crear una función EsPalindromo que reciba una cadena y devuelva true si es un palíndromo (se lee igual al
//derecho y al revés, ignorando mayúsculas y espacios).

namespace N_2
{
    internal class Program
    {
        static bool VerificarPalindromo(string frase)
        {
            frase = frase.Replace(" ", "").ToLower();

            char[] letras = frase.ToCharArray();
            Array.Reverse(letras);

            string textoInvertido = new string(letras);

            return frase == textoInvertido;
        }

        static void Main()
        {
            Console.Write("Ingrese una palabra o frase: ");
            string cadena = Console.ReadLine();

            if (VerificarPalindromo(cadena))
                Console.WriteLine("Es un palíndromo.");
            else
                Console.WriteLine("No es un palíndromo.");
        }
    }
}
