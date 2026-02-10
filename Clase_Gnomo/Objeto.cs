using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clase_Gnomo
{
    public class Objeto
    {
        private String tipo;
        private double valor;

        public Objeto(String tipo, double valor)
        {
            this.tipo = tipo;
            this.valor = valor;
        }
    }
}
