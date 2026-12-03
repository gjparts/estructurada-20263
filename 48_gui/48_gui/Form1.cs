namespace _48_gui
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cajaA_TextChanged(object sender, EventArgs e)
        {
            try
            {
                Errores.Visible = false; //ocultar mensaje de error
                double a, b, c, d;
                a = double.Parse(cajaA.Text);
                b = double.Parse(cajaB.Text);
                c = double.Parse(cajaC.Text);
                d = double.Parse(cajaD.Text);

                double numerador = a + b;
                double denominador = c - d;
                if (denominador == 0)    //validacion
                {
                    Errores.Text = "c-d no puede ser cero";
                    Errores.Visible = true;
                }
                double division = numerador / denominador;
                if (division < 0)    //validacion
                {
                    Errores.Text = "(a+b)/(c-d) no puede ser negativo";
                    Errores.Visible = true;
                }
                double r = Math.Sqrt(division);
                Resultado.Text = Math.Round(r, 4).ToString();
            }
            catch (Exception)
            {
                Errores.Text = "Solo se acepta numeros";
                Errores.Visible = true; //mostrar mensaje de error
            }
        }

        private void cajaB_TextChanged(object sender, EventArgs e)
        {
            cajaA_TextChanged(sender, e); //reutilizar el codigo de cajaA (funcion)
        }

        private void cajaC_TextChanged(object sender, EventArgs e)
        {
            cajaA_TextChanged(sender, e); //reutilizar el codigo de cajaA (funcion)
        }

        private void cajaD_TextChanged(object sender, EventArgs e)
        {
            cajaA_TextChanged(sender, e); //reutilizar el codigo de cajaA (funcion)
        }
    }
}
