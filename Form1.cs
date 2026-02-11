namespace Proyecto_de_grafica
{
    public partial class Form1 : Form
    {

        // declarar los objetos y las variables
        public Graphics lona; //Lienzo Para Dibujar 
        public Pen lapiz; // Dibuja Contornos
        public SolidBrush brocha; // Dibuja Relleno





        public Form1()
        {

            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        { //Crear Los Objetos Graficos
            lona = CreateGraphics(); // creando la lona
            lapiz = new Pen(Color.Red);
            brocha = new SolidBrush(Color.Blue);
            // llenar la combobox los duametros de la brocha
            // llenar con un ciclo for
            for (int i=5; i<=100;i+=5)

            {
                
            }



        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        { // Salir 
            Application.Exit();

        }

        private void guardarToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void dibujarToolStripMenuItem_Click(object sender, EventArgs e)
        {




        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            //Chercar si esta presinado un boton
            if (e.Button == MouseButtons.Left)
            {
                lona.FillEllipse(brocha, e.X, e.Y, 60, 60);
            }
        }

        private void limpiarPantallaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Limpia la lona de acuerdo a la color de fondoe 
            // por default
            lona.Clear(this.BackColor);
        }

        private void cambiarColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // cambiamos el color de brocha
            colorDialog1.ShowDialog(this);
            brocha.Color = colorDialog1.Color; //el color seleccionado

        }
    }
}
