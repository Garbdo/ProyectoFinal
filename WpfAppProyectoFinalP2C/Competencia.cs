using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfAppProyectoFinalP2C
{
    public class Competencia
    {
        //Propiedades
        public string Codigo { get; set; }
        public string Fecha { get; set; }
        public string Nombre { get; set; }
        public string Sede { get; set; }
        public string Estado { get; set; }
        public string Nota { get; set; }
        public bool YaInscrito { get; set; }

        //Constructores
        public Competencia()
        {
        }
        public Competencia(string codigo, string fecha, string nombre, string sede, string estado,string nota)
        {
            this.Codigo = codigo;
            this.Fecha = fecha;
            this.Nombre = nombre;
            this.Sede = sede;
            this.Estado = estado;
            this.Nota = nota;
            this.YaInscrito = false;
        }
    }
}
