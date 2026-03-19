using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodosBusqueda.Ejercicios.Binaria
{
    public class BinariaCalificacion
    {
        public void Run()
        {
            Console.Clear();
            int[] notas = { 65, 70, 75, 82, 88, 91, 95, 98, 100 };

            Console.Write("Ingrese la calificación que desea buscar: ");
            if (int.TryParse(Console.ReadLine(), out int notaBuscada))
            {
                int inicio = 0;
                int fin = notas.Length - 1;
                bool encontrada = false;

                while (inicio <= fin)
                {
                    int medio = inicio + (fin - inicio) / 2;

                    if (notas[medio] == notaBuscada)
                    {
                        encontrada = true;
                        Console.WriteLine($"Calificación {notaBuscada} encontrada en el índice {medio}.");
                        break;
                    }

                    if (notas[medio] < notaBuscada)
                    {
                        inicio = medio + 1; 
                    }
                    else
                    {
                        fin = medio - 1; 
                    }
                }

                if (!encontrada)
                {
                    Console.WriteLine("No se encontró ningún estudiante con esa calificación.");
                }
            }
            else
            {
                Console.WriteLine("Debe ingresar un número.");
            }
            Console.ReadKey();
        }
    }
}
