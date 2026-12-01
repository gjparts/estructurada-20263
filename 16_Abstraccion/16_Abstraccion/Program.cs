namespace _16_Abstraccion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*En C# y en JAVA no se puede instanciar un objeto a partir
             de una clase abstracta por medios tradicionales.*/

            //SerVivo ser1 = new SerVivo();

            //En cambio un hijo de una clase abstracta si puede ser instanciado:
            Gato gato1 = new Gato("Tinieblo");
            gato1.Vivir();
            //no olvide que tambien se puede llamar algun metodo por separado:
            gato1.Desplazarse();
            gato1.Dormir();
        }
    }
}
