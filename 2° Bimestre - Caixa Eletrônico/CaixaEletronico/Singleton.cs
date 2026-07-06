using CaixaEletronico.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CaixaEletronico
{
    public sealed class Singleton
    {
        private static Singleton _instance;
        public List<Conta> contas;

        public static Singleton Instance
        {
            get {
                if (_instance == null)
                {
                    _instance = new Singleton();
                }
                return _instance;
            }
        }

        private Singleton() {
            contas = new List<Conta>()
            {
                new CPoupanca("1234"),
                new CCorrente("111", 500)
            };
        }

        public Conta BuscarConta(string numero)
        {
            Conta c = contas.Find(c => c.Numero == numero);
            return c;
        }
    }
}