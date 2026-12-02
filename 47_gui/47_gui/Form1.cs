namespace _47_gui
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Calcular_Click(object sender, EventArgs e)
        {
            //bloque de caza de errores en caso de problemas de conversion
            try
            {
                //variables de trabajo
                double x, y, z, r;
                //pasar el numero de cada TextBox hacia la variable respectiva
                x = double.Parse(cajaX.Text);
                y = double.Parse(cajaY.Text);
                z = double.Parse(cajaZ.Text);

                //validaciones
                //Si z es CERO no se permite porque es division por cero
                if (z == 0) MessageBox.Show("z no puede ser CERO");
                //Si el contenido de la raiz es negativo, no es posible
                if (x - y < 0) MessageBox.Show("la resta x-y no puede ser negativa");

                //realizar la operacion:
                r = Math.Sqrt(x - y) / z;
                //colocar el resultado en el TextBox respectivo convertido a texto
                //a dos decimales
                Resultado.Text = Math.Round(r,2).ToString();
            }
            catch (Exception)
            {
                MessageBox.Show("Solo se admite numeros");
            }
        }
    }
}
