using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clase007
{
    public class Entrenador
    {

        private string nombre;
        private DateTime fechaInicioCarrera;

        public string Nombre { get { return nombre; } set { nombre = value; } } 
        public DateTime FechaInicioCarrera { get { return fechaInicioCarrera; } set { fechaInicioCarrera = value; } } 
        public int Experiencia
        {
            get 
            {
                int exp = DateTime.Today.Year - fechaInicioCarrera.Year;  
                return exp;
            }

        }

    }
}
