using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Listas
{
    public class ListaDinamica
    {
        public Nodo inicio;

        public String IngresarInicio(Object elm)
        {
            Nodo nuevo = new Nodo(elm);
            if (inicio != null)
            {
                nuevo.Sig = inicio;
                inicio = nuevo;
            }
            else
            {
                inicio = nuevo;
            }
            return "Ingreso exitoso";
        }
        public String IngresoFinal(Object elm)
        {
            Nodo nuevo = new Nodo(elm);
            if (inicio != null)
            {
                Nodo aux = nuevo;
                while (aux.Sig != null)
                {
                    aux = aux.Sig;
                }
            }
            return "Ingreso exitoso";
        }
    }
}
