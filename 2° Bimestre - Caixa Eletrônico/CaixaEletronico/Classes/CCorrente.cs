using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CaixaEletronico.Classes
{
    public class CCorrente : Conta
    {
        private bool especial;


        public bool Especial { 
            get => this.especial; 
            set => this.especial = value;
        }


        public CCorrente(string numero, double limite) : base(numero)
        {
            this.limite = limite;
        }
    }
}