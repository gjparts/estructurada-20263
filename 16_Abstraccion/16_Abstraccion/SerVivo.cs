using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _16_Abstraccion
{
    /*Una clase abstracta es aquella utilizada como plantilla
     para ser heredada y que sirva como modelo para otras clases.
    Esto ocurre a traves de las estandarizacion de metodos los cuales
    se vuelven obligagorios de implementar en los hijos.*/
    public abstract class SerVivo //lleva la clausula abstract
    {
        //Propiedades
        public string Especie { get; set; }

        //Constructor
        public SerVivo(string especie)
        {
            this.Especie = especie;
        }

        //Metodos
        //Metodos abstractos: son metodos que no llevan definicion
        //unicamente llevan la firma, tambien se les conoce como prototipos
        public abstract void Hablar();
        public abstract void Desplazarse();
        public abstract void Alimentarse();
        public abstract void Dormir();

        //Metodos concretos: son los metodos normales de toda la vida
        //o sea aquellos que no son abstractos
        public void Vivir()
        {
            //por ejemplo este metodo va a depender de los metodos abstractos
            this.Hablar();
            this.Desplazarse();
            this.Alimentarse();
            this.Dormir();
        }
    }
}
