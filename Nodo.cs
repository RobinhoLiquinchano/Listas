using System;


using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Listas
{
    public class Nodo
    {
        private Object info;
        private Nodo sig;

        public Nodo(Object dato) {
            this.info = dato;
            this.sig = null;
        }
        public Object Info{
            get { return this.info; }
            set { this.info = value; }
        }
        public Nodo Sig { 
            get { return this.sig; }
            set { this.sig = value; }
        }
    }
}
