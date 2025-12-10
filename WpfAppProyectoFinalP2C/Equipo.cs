using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfAppProyectoFinalP2C
{
    internal class Equipo
    {
        // Propiedades
        public string NombreEquipo { get; set; }
        public string Institucion { get; set; }
        public string TipoInstitucion { get; set; }
        public string Codigo { get; set; }
        public string TipoCompetencia { get; set; }
        public int Nota { get; set; }

        //Constructores
        public Equipo()
        {
        }

        public Equipo(string nombreEquipo, string institucion, string tipoInstitucion, string codigo, string tipoCompetencia)
        {
            this.NombreEquipo = nombreEquipo;
            this.Institucion = institucion;
            this.TipoInstitucion = tipoInstitucion;
            this.Codigo = codigo;
            this.TipoCompetencia = tipoCompetencia;
            this.Nota = 0;
        }

        public string ToCsvLine()
        {
            return $"{NombreEquipo},{Institucion},{TipoInstitucion},{Codigo},{TipoCompetencia},{Nota}";
        }
    }
}
