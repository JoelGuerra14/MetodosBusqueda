using MetodosBusqueda.Ejercicios.Binaria;
using MetodosBusqueda.Ejercicios.Externa;
using MetodosBusqueda.Ejercicios.Secuencial;
using System;

namespace AlgoritmosBusqueda
{
    public class Menu
    {
        public void Run()
        {
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("              ALGORITMOS DE BÚSQUEDA              ");
                Console.WriteLine("==================================================");
                Console.WriteLine("PARTE I - Búsqueda Secuencial");
                Console.WriteLine("1. Verificar asistencia en lista");
                Console.WriteLine("2. Revisar si un producto está agotado");
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("PARTE II - Búsqueda Binaria");
                Console.WriteLine("3. Buscar calificación específica");
                Console.WriteLine("4. Validación de código de descuento");
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("PARTE III - Búsqueda Externa");
                Console.WriteLine("5. Verificar existencia de cliente (Cédulas)");
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("0. Salir");
                Console.WriteLine("==================================================");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        new SecuencialAsistencia().Run();
                        break;
                    case "2":
                        new SecuencialProductos().Run();
                        break;
                    case "3":
                        new BinariaCalificacion().Run();
                        break;
                    case "4":
                        new BinariaDescuento().Run();
                        break;
                    case "5":
                        new ExternaCedulas().Run();
                        break;
                    case "0":
                        Console.WriteLine("Saliendo...");
                        continuar = false;
                        break;
                    default:
                        Console.WriteLine("Opción Inválida...");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}