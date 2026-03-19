using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodosBusqueda.Ejercicios.Binaria
{
    public class BinariaDescuento
    {
        public void Run()
        {
            Console.Clear();
            int[] codigosDescuento = { 1050, 2033, 3080, 4015, 5099, 6021, 7088 };

            Console.Write("Ingrese su código de descuento: ");
            if (int.TryParse(Console.ReadLine(), out int codigoIngresado))
            {
                int inicio = 0;
                int fin = codigosDescuento.Length - 1;
                bool valido = false;

                while (inicio <= fin)
                {
                    int medio = inicio + (fin - inicio) / 2;

                    if (codigosDescuento[medio] == codigoIngresado)
                    {
                        valido = true;
                        break;
                    }

                    if (codigosDescuento[medio] < codigoIngresado)
                    {
                        inicio = medio + 1;
                    }
                    else
                    {
                        fin = medio - 1;
                    }
                }

                if (valido)
                {
                    Console.WriteLine("Código valido. Descuento aplicado.");
                }
                else
                {
                    Console.WriteLine("Código inválido o inexistente.");
                }
            }
            else
            {
                Console.WriteLine("Entrada inválida.");
            }
            Console.ReadKey();
        }
    }
}
