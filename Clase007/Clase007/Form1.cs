namespace Clase007
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        List<Juego> listaJuegos = new List<Juego>();
        Juego juego1 = new Juego();
        Juego juego2 = new Juego();
        Juego juego3 = new Juego(); 



        private void RefrescarDatos()
        {

            DataGridView1.DataSource = null;
            DataGridView1.DataSource = unTorneo.ListasPartidas();          
        }
    }
}
