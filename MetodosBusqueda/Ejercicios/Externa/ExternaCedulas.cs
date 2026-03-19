using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodosBusqueda.Ejercicios.Externa
{
    public class ExternaCedulas
    {
        public void Run()
        {
            Console.Clear();
            Console.WriteLine("Generando registro masivo de clientes (1000+ cédulas)...");

            string[] baseDatosCedulas = new string[1500];
            Random rnd = new Random();

            for (int i = 0; i < baseDatosCedulas.Length; i++)
            {
                // Generar cédulas random de 11 dígitos
                baseDatosCedulas[i] = rnd.Next(100, 999).ToString() +
                                      rnd.Next(1000000, 9999999).ToString() +
                                      rnd.Next(0, 9).ToString();
            }

            // Cedula de prueba para poder buscarla
            string cedulaPrueba = "40212345678";
            baseDatosCedulas[750] = cedulaPrueba;

            Console.Write("Ingrese el número de cédula a buscar (sin guiones): ");
            string cedulaBuscada = Console.ReadLine();

            bool encontrada = false;
            int operacionesLectura = 0;

            foreach (string cedula in baseDatosCedulas)
            {
                operacionesLectura++; 
                if (cedula == cedulaBuscada)
                {
                    encontrada = true;
                    break;
                }
            }

            if (encontrada)
            {
                Console.WriteLine($"\nCliente encontrado en la base de datos.");
            }
            else
            {
                Console.WriteLine($"\nCliente NO registrado.");
            }

            Console.WriteLine($"Operaciones de lectura: {operacionesLectura}");
            Console.ReadKey();
        }
    }
}
