using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clase007
{
    internal class Equipo
    {

        private List<Jugador> listaJugadores;
        private Entrenador entrenador;

        public Equipo()
        {

            listaJugadores = new List<Jugador>();

        }

        public List<Jugador> ListaJugador { get { return listaJugadores; } }  
        public Entrenador Entrenador { get { return entrenador; } set { entrenador = value; } }

            public string AgregarJugador(Jugador unJugador)
        {

            var jugadorAgregados = listaJugadores.FirstOrDefault(x => x.Nombre == unJugador.Nombre);

                if(jugadorAgregados == null)
            {

                listaJugadores.Add(unJugador);
                return "jugador agregado al quipo";

            }

        }

    }
}
