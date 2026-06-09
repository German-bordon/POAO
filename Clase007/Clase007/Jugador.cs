using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clase007
{
    public class Jugador
    {

        private string nombre;
        private string rango; 
        private Region region;

        public string Nombre { get { return nombre; } set { nombre = value; } }
        public string Rango { get { return rango; } set { rango = value; } }
        public Region Region { get { return region; } set { region = value; } }

    }

    public enum Region 
    {
            
    }
}
