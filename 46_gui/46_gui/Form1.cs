namespace _46_gui
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Ha hecho click en el boton");
            MessageBox.Show("Algo deberia pasar....");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //El evento Load de un Form ocurre
            //cuando se hace la instanciacion del objeto
            //para dicho Form, o sea sucede antes de dibujar el Form
            MessageBox.Show("Formulario instanciado");
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            /*El evento Shown sucede cuando el Form
             ha sido dibujado en la pantalla*/
            MessageBox.Show("Bienvenido");
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            //Evento que ocurre cuando se ha terminado de cerrar el Form
            MessageBox.Show("Adios");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Contenido de la caja de texto: {textBox1.Text}");
        }
    }
}
