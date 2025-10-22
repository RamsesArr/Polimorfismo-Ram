using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo_Ram
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("*****Sistema de Exportacion de Archivos*****");
            Console.WriteLine("Escribe el nombre del archivo");
            string nombreArchivo = Console.ReadLine();

            Console.Write("Escribe contenido a exportar");
            string contenido = Console.ReadLine();

            Console.WriteLine("Seleccione el formato de exportacion:");
            Console.WriteLine("1.- Exel(.xls)");
            Console.WriteLine("2.- Bloc de Notas(.txt)[Generico]");
            Console.WriteLine("Opcion:");

            string opcion = Console.ReadLine();

            Exportador exportador;
            switch (opcion)
            {
                case "1":
                    exportador = new ExportarExel(nombreArchivo, contenido);
                    exportador.Exportar();
                    break;
                case "2":
                    exportador = new Exportador(nombreArchivo, contenido); 
                    break;
                default:
                    Console.WriteLine("Opcion no valida.Se exportará´por defecto a Bloc de Notas");
                    exportador = new Exportador(nombreArchivo, contenido);
                    break;
            }
            Console.ReadLine();
            exportador.Exportar();
        }
    }
}
