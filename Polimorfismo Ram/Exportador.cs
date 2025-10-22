using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo_Ram
{
    internal class Exportador
    {
        public Exportador(string nombreArchivo, string contenido)
        {
            NombreArchivo = nombreArchivo;
            Contenido = contenido;
        }

        public string NombreArchivo { get; set; }
        public string Contenido { get; set; } // Agregar la propiedad faltante

        public virtual void Exportar()
        {
            string ruta = Path.Combine
                (Environment.GetFolderPath(Environment.SpecialFolder.Desktop), $"{NombreArchivo}.txt");
            File.WriteAllText(ruta, Contenido);
            Console.WriteLine($"Archivo Exportado como txt a: {ruta}");
        }
    }
}

