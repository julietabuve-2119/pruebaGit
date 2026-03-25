using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioAlumnos
{
    internal class Alumnos
    {
        private string nombre;
        private string apellido;
        private int documento;
        private int edad;
        private int nota;


        public Alumnos()
        {

        }
        public Alumnos (string nombre, string apellido, int documento, int edad, int nota)
        {
            this.nombre= nombre;
            this.apellido= apellido;
            this.documento= documento;
            this.edad= edad;
            this.nota= nota;
        }

        //GET Y SET
        public string GetNombre()
        {
            return this.nombre;
        }
        public void SetNombre(string nombre)
        {
            this.nombre = nombre;
        }
        //-----------------------------------

        public string GetApellido()
        {
            return this.apellido;
        }

        public void SetApellido(string apellido)
        {
            this.apellido = apellido;
        }
        //------------------------------------

        public int GetDocumento()
        {
            return this.documento;
        }

        public void SetDocumento(int documento)
        {
            this.documento = documento;
        }

        //-----------------------------------

        public int GetEdad()
        {
            return this.edad;
        }

        public void SetEdad(int edad)
        {
            this.edad= edad;
        }

        //---------------------------------

        public int GetNota()
        {
            return this.nota;
        }

        public void SetNota(int nota)
        {
            this.nota = nota;
        }
        //----------------------------------------
    }
}
