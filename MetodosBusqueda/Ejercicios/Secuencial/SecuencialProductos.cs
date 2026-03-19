using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodosBusqueda.Ejercicios.Secuencial
{
    public class SecuencialProductos
    {
        public void Run()
        {
            Console.Clear();
            string[] agotados = { "Laptop HP", "Teclado Mecanico", "Monitor 24", "Raton Inalambrico" };

            Console.Write("Ingrese el producto que desea verificar: ");
            string productoBuscado = Console.ReadLine();

            int posicion = -1;

            for (int i = 0; i < agotados.Length; i++)
            {
                if (agotados[i].Equals(productoBuscado, StringComparison.OrdinalIgnoreCase))
                {
                    posicion = i;
                    break;
                }
            }

            if (posicion != -1)
            {
                Console.WriteLine($"El producto está AGOTADO. Indice:{posicion}");
            }
            else
            {
                Console.WriteLine("El producto SÍ está disponible.");
            }
            Console.ReadKey();
        }
    }
}
