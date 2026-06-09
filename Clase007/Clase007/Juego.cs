using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clase007
{
    public class Juego
    {

        private string nombre;
        private string categoria;
        private int cantidadJugadores;

        public string Nombre { get { return nombre; } set { nombre = value; } }
        public string Categoria { get { return categoria; } set { categoria = value; } }
        public int NombreJugadores { get { return cantidadJugadores; } set {  cantidadJugadores = value; } }

    }
}
