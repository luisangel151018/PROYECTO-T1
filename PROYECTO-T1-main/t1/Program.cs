using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace t1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int cliente = 0;
            double precio, pDescuento = 0, pFinal = 0, igv = 0, descuento = 0;
            string tipoCliente = "";


            Console.WriteLine("=== SISTEMA DE FACTURACIÓN ===");

            Console.Write("Ingrese nombre del producto porfavor: ");
            string nomproduc = Console.ReadLine();

            Console.Write("Ingrese precio base del producto: S/ ");
            precio = double.Parse(Console.ReadLine());

            Console.WriteLine("\nTipo de cliente:");
            Console.WriteLine("1 - Frecuente");
            Console.WriteLine("2 - Nuevo");
            Console.WriteLine("3 - Corporativo");
            Console.Write("Ingrese tipo de cliente: ");
            cliente = int.Parse(Console.ReadLine());
            if (cliente == 1 || cliente == 2 || cliente == 3)
            {

                switch (cliente)
                {
                    case 1: tipoCliente = "Frecuente"; break;
                    case 2: tipoCliente = "Nuevo"; break;
                    case 3: tipoCliente = "Corporativo"; break;
                }
                if (tipoCliente == "Frecuente")
                {
                    descuento = 0.10;
                }
                else if (tipoCliente == "Nuevo")
                {
                    descuento = 0;
                }
                else if (tipoCliente == "Corporativo")
                {
                    descuento = 0.15;
                }
                pDescuento = precio - precio * descuento;
                igv = pDescuento * 0.18;
                pFinal = pDescuento + igv;

                Console.WriteLine($"\nResumen de Facturación:");
                Console.WriteLine($"Producto: {nomproduc}");
                Console.WriteLine($"Precio Base: S/ {precio:N2}");
                Console.WriteLine($"Tipo de Cliente: {tipoCliente}");
                Console.WriteLine($"Descuento aplicado: {descuento * 100}%");
                Console.WriteLine($"Precio con descuento: S/ {pDescuento:N2}");
                Console.WriteLine($"IGV (18%): S/ {igv:N2}");
                Console.WriteLine($"Precio Final: S/ {pFinal:N2}");

            }
            else
            {
                Console.WriteLine("Error: ingrese una opción valida.");
            }
            Console.ReadKey();
        }
    }
}
