using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfAppProyectoFinalP2C
{
    internal class Staff
    {
        //Propiedades
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Celular { get; set; }
        public string FechaNacimiento { get; set; } // String porque viene de un TextBox validado
        public string Ciudad { get; set; }
        public string Correo { get; set; }
        public string Contrasena { get; set; }

        //Constructores
        public Staff() { }

        //
        public Staff(string nombre, string apellido, string celular, string fechaNacimiento, string ciudad, string correo, string contrasena)
        {
            Nombre = nombre;
            Apellido = apellido;
            Celular = celular;
            FechaNacimiento = fechaNacimiento;
            Ciudad = ciudad;
            Correo = correo;
            Contrasena = contrasena;
        }

        public string ToCsvLine()
        {
            // Formato: NombreApellido,Celular,Fecha,Ciudad,Correo,Contraseña
            return $"{Nombre}{Apellido},{Celular},{FechaNacimiento},{Ciudad},{Correo},{Contrasena}";
        }
    }
}
