using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clase007
{
    public class Partida
    {
        private string descripcion;
        private Equipo equipoLocal;
        private Equipo equipoVisitante;
        private DateTime fecha;
        private string resultado;

        public string Descripcion { get { return descripcion; } set { descripcion = value; }}
        public Equipo EquipoLocal { get { return equipoLocal; } set { equipoLocal = value; }}
        public Equipo EquipoVisitante { get { return equipoVisitante; } set { equipoVisitante = value; }}
        public DateTime Fecha { get { return fecha; } set { fecha = value; }}
        private string Resultado { get { return resultado; } set { resultado = value; }}
    }
}
