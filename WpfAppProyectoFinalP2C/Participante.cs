using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfAppProyectoFinalP2C
{
    internal class Participante
    {   // Propiedades
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Matricula { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Curso { get; set; }
        public string Celular { get; set; }
        public string CodigoEquipo { get; set; } //Relación con el Equipo
        public string Correo { get; set; }
        public string Contrasena { get; set; }
        //Constructores
        public Participante()
        {
        }

        public Participante(string nombre, string apellido, string matricula, DateTime fechaNacimiento,
                            string curso, string celular, string codigoEquipo, string correo, string contrasena)
        {
            this.Nombre = nombre;
            this.Apellido = apellido;
            this.Matricula = matricula;
            this.FechaNacimiento = fechaNacimiento;
            this.Curso = curso;
            this.Celular = celular;
            this.CodigoEquipo = codigoEquipo;
            this.Correo = correo;
            this.Contrasena = contrasena;
        }
        //Funcionalidades
        public string ToCsvLine()
        {
            return $"{Nombre}{Apellido},{Matricula},{FechaNacimiento:dd/MM/yyyy},{Curso},{Celular},{CodigoEquipo},{Correo},{Contrasena}";
        }
    }
}
