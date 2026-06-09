using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clase007
{
    public class Torneo
    {

        private string nombre;
        private string formato;
        private Juego juego;
        private DateTime fechaIni;
        private DateTime fechaFin;
        private Formato formato;
        private Estado estado;
        private List<Partida> listaPartidas;



        pubic Torneo()
        {
            listaPartidas = new List<Partida>();
        }

        public string Nombre { get { return nombre; }set { nombre = value; } }
        public Juego Juego { get { return juego; }set { juego = value; } }
        public DateTime FechaIni { get { return fechaIni; } set { fechaIni = value; } }
        public DateTime FechaFin { get { return fechaFin; } set { fechaFin = value; } }
        public Formato Formato { get { return formato; } set { formato = value; } }
        public Estado Estado { get { return estado; } set { estado = value; } }


        public string AgregarPartida(Partida nuevaPartida)
        {
            
            listaPartidas.Add(nuevaPartida);
            return "partida agragada";


        }

        public inReadOnlyCollection<Partida>

    }

    public enum Formato
    {
        bo1,  bo3,  bo5, 

    }

}
