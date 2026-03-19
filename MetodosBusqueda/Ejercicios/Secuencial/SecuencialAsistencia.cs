using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodosBusqueda.Ejercicios.Secuencial
{
    public class SecuencialAsistencia
    {
        public void Run()
        {
            Console.Clear();
            string[] nombres = { "Joel", "Jesus", "Jose", "Johaly", "Juan", "Francis" };

            Console.Write("Ingrese el nombre del estudiante a buscar: ");
            string nombreBuscado = Console.ReadLine();

            bool encontrado = false;

            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i].Equals(nombreBuscado, StringComparison.OrdinalIgnoreCase))
                {
                    encontrado = true;
                    break;
                }
            }

            if (encontrado)
            {
                Console.WriteLine($"El estudiante {nombreBuscado} SÍ asistió.");
            }
            else
            {
                Console.WriteLine($"El estudiante {nombreBuscado} NO está en la lista de asistencia.");
            }
            Console.ReadKey();
        }
    }
}
