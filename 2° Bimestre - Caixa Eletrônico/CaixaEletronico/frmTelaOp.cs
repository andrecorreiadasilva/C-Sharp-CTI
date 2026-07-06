using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CaixaEletronico.Classes;

namespace CaixaEletronico
{
    public partial class frmTelaOp : Form
    {
        private Singleton s;
        string texto;
        Conta c;
        public frmTelaOp(string texto, Conta c)
        {
            InitializeComponent();
            lbTipo.Text = texto;
            this.c = c;
            if (lbTipo.Text == "Transferir")
                pnlTransf.Visible = true;
            else
                pnlTransf.Visible = false;
        }

        private void frmTelaOp_Load(object sender, EventArgs e)
        {
            s = Singleton.Instance;
        }

        private void btRealizar_Click(object sender, EventArgs e)
        {
            if (lbTipo.Text == "Depósito")
            {
                if (c.Depositar((double)numValor.Value))
                    MessageBox.Show("Parabéns! Você depositou!");
                else
                    MessageBox.Show("Falhaste!");
            }
            if (lbTipo.Text == "Saque")
            {
                if (c.Sacar((double)numValor.Value))
                    MessageBox.Show("Parabéns! Você sacou!");
                else
                    MessageBox.Show("Falhaste!");
            }
            if (lbTipo.Text == "Transferir")
            {
                string? conta = txtContaTransf.Text;
                Conta cT = s.contas.Find(contas => contas.Numero == conta);
                if (cT != null) 
                {
                    if (c.Transferir(cT, (double)numValor.Value))
                        MessageBox.Show("Transferência bem sucedida!");
                    else
                        MessageBox.Show("Falhaste!");
                }
                else
                {
                    MessageBox.Show("Digite uma conta existente");
                }
               
            }
            frmTelaP frmTelaP = new frmTelaP(c);
            frmTelaP.Show();
            this.Close();
        }

        private void txtContaTransf_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
