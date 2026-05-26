using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EVALUACIONT2
{
    public class NodoP
    {
        public Empleado Valor;
        public NodoP Izqu;
        public NodoP Dere;
        public NodoP(Empleado valor)
        {
            Valor = valor;
            Izqu = null;
            Dere= null;
        }

    }
}
