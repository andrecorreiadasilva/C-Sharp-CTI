using CaixaEletronico.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CaixaEletronico
{
    public partial class frmTelaP : Form
    {
        private Singleton s;
        Conta c;
        public frmTelaP(Conta c)
        {
            InitializeComponent();
            lbSaldo.Text = c.Saldo.ToString("c");
            this.c = c;
        }

        private void frmTelaP_Load(object sender, EventArgs e)
        {
            s = Singleton.Instance;
        }

        private void btDepositar_Click(object sender, EventArgs e)
        {
            frmTelaOp frmTelaOp = new frmTelaOp("Depósito", c);
            frmTelaOp.Show();
            this.Hide();
        }

        private void btSacar_Click(object sender, EventArgs e)
        {
            frmTelaOp frmTelaOp = new frmTelaOp("Saque", c);
            frmTelaOp.Show();
            this.Hide();
        }

        private void btTransferir_Click(object sender, EventArgs e)
        {
            frmTelaOp frmTelaOp = new frmTelaOp("Transferir", c);
            frmTelaOp.Show();
            this.Hide();
        }

        private void lbSaldo_Click(object sender, EventArgs e)
        {

        }

        private void btVerExtrato_Click(object sender, EventArgs e)
        {
            frmExtrato frmExtrato = new frmExtrato(c);
            frmExtrato.Show();
            this.Hide();
        }

        private void btVoltar_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmInicial frmInicial = new frmInicial();
            frmInicial.Show();
        }
    }
}
