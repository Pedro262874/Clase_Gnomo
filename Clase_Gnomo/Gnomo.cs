using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Clase_Gnomo
{
    public class Gnomo
    {
        protected String nombre;
        protected String color;
        protected int vida;


        public Gnomo(String nombre, String color, int vida)
        {
            this.nombre = nombre;
            this.color = color;
            this.vida = vida;
        }
    }

    

}
