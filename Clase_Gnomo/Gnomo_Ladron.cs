using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clase_Gnomo
{
    public class Gnomo_Ladron
    {
        private String especialidad;

        public Gnomo_Ladron(String especialidad)
        {
            this.especialidad = especialidad;
        }

        public Boolean robarObjeto(Objeto objeto)
        {
            if (objeto != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
