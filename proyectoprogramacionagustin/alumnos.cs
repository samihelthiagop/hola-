using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionCentroMedico
{
    internal class alumnos
    {
        public string Dni { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Genero { get; set; }
        public string Curso { get; set; }
        public bool Activo { get; set; }

        public alumnos(string dni, string nombre, string apellido, string genero, string curso, bool activo)
        {
            Dni = dni;
            Nombre = nombre;
            Apellido = apellido;
            Genero = genero;
            Curso = curso;
            Activo = activo;
        } 


    }
}
