using System;
using System.Collections.Generic;   
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gnomos
{
    public class GnomoLadron : Gnomo
    {
        private string especialidad;

        public GnomoLadron(string nombre, string color, string especialidad)
            : base(nombre, color)
        {
            this.especialidad = especialidad;
        }

        // Método público
        public static bool RobarObjeto(Objeto objeto)
        {
            if (objeto != null)
            {
                return true; 
            }

            return false;
        }
    }
}
