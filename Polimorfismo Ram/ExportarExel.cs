using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO; // Agregar esta línea para corregir CS0103

namespace Polimorfismo_Ram
{
    internal class ExportarExel : Exportador
    {
        // Asumiendo que 'Contenido' y 'NombreArchivo' son miembros protegidos o públicos de la clase base 'Exportador'.
        // Si no existen, deben declararse en la clase base como propiedades protegidas o públicas.

        public ExportarExel(string nombreArchivo, string contenido) : base(nombreArchivo, contenido)
        {
        }
        public override void Exportar()
        {
            string ruta = Path.Combine
                (Environment.GetFolderPath(Environment.SpecialFolder.Desktop), $"{NombreArchivo}.xls");
            File.WriteAllText(ruta, Contenido);

            Console.WriteLine($"Archivo Exportado como Exel a: {ruta}");
        }
    }
}

