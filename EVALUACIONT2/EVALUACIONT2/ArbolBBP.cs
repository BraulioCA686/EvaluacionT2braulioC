using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EVALUACIONT2
{
    public class ArbolBBP
    {
        public NodoP Primero;


        public ArbolBBP()
        {
            Primero = null;
        }

        public void  Agrega(Empleado empleado)
        {
            Primero = AgregarRecursivo(Primero, empleado);
        }

        private NodoP AgregarRecursivo(NodoP nodo, Empleado empleado)
        {
            if (nodo == null)
            {
                return new NodoP(empleado);
            }
            if (empleado.Codigo < nodo.Valor.Codigo)
            {
                nodo.Izqu = AgregarRecursivo(nodo.Izqu, empleado);

            }
            else if (empleado.Codigo > nodo.Valor.Codigo)
            {
                nodo.Dere = AgregarRecursivo(nodo.Dere, empleado);
            }
            return nodo;
        }

        public void MuestraInCodigo()
        {
            Console.WriteLine("\n====RECORRIDO INORDEN====");

        }
        private void InOrden(NodoP nodo)
        {
            if(nodo !=null)
            {
                InOrden(nodo.Izqu);
                Console.WriteLine(nodo.Valor);
                InOrden(nodo.Dere);

            }
        }
        public void MuestraPosAntiguedad()
        {
            Console.WriteLine("\n====RECORRIDO POSORDEN====");
            PosOrden(Primero);
        }
        private void PosOrden(NodoP nodo)
        {
            if(nodo!=null)
            {
                PosOrden(nodo.Izqu);
                PosOrden(nodo.Dere);
                Console.WriteLine(nodo.Valor);

            }

        }
        public int MayoresA(int antiguedad)
        {
            return ContarMayores(Primero, antiguedad);
        }
        private int ContarMayores(NodoP nodo, int antiguedad)

        {
            if (nodo == null)
            {
                return 0;
            }
            int contador = 0;

            if (nodo.Valor.Antiguedad > antiguedad)
            {
                contador = 1;
            }

            return contador
                + ContarMayores(nodo.Izqu, antiguedad)
            +ContarMayores(nodo.Dere, antiguedad);
        }
        public string Penultimo()
        {
            if(Primero==null)
            {
                return "Arbol Vacio";
            }

            NodoP actual=Primero;
            NodoP padre = null;

            while(actual.Dere !=null)
            {
                padre = actual;
                actual = actual.Dere;

            }

            if(padre==null)
            {
                return "Solo Existe un Empleado";
            }

            return padre.Valor.ToString();


        }

        }
    }
