using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//3. Crear una función llamada Login, que reciba un nombre de usuario y contraseña. La función debe devolver
//true si el usuario es "admin" y la contraseña es "1234", y permitir hasta 3 intentos antes de bloquear el
//acceso. Mostrar en el programa principal si el acceso fue concedido o denegado.

namespace N_3
{
    internal class Program
    {
        static bool ValidarUsuario(string nombreUsuario, string clave)
        {
            return nombreUsuario == "admin" && clave == "1234";
        }

        static void Main()
        {
            int cantidadIntentos = 0;
            bool ingresoCorrecto = false;

            while (cantidadIntentos < 3 && !ingresoCorrecto)
            {
                Console.Write("Usuario: ");
                string usuarioIngresado = Console.ReadLine();

                Console.Write("Contraseña: ");
                string claveIngresada = Console.ReadLine();

                ingresoCorrecto = ValidarUsuario(usuarioIngresado, claveIngresada);

                if (ingresoCorrecto)
                {
                    Console.WriteLine("Bienvenido al sistema.");
                }
                else
                {
                    Console.WriteLine("Datos incorrectos.");
                    cantidadIntentos++;
                }
            }

            if (!ingresoCorrecto)
            {
                Console.WriteLine("Cuenta bloqueada.");
            }
        }
    }
}
