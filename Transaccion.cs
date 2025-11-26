using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Listas
{
    public class Transaccion
    {
        private String numeroCedula;
        private String fechaTransaccion;
        private char tipoTransaccion;
        private double cantidad;


        public Transaccion(string numeroCedula,char tipoTrasaccion,double cantiadd) {
            this.numeroCedula= numeroCedula;
            this.fechaTransaccion = System.DateTime.Now.ToString();
            this.tipoTransaccion = tipoTrasaccion;
            this.cantidad = cantiadd;
        }

        public String NumeroCedual
        {
            get { return this.numeroCedula; }
            set { this.numeroCedula = value; }
        }
        public String FechaTrasaccion
        {
            get { return this.fechaTransaccion; } 
        }
        public char TipoTrasaccion {
            get { return this.tipoTransaccion; }
            set { this.tipoTransaccion = value; }
        }
    }
}
