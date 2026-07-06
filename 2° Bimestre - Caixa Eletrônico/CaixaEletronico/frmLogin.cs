using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CaixaEletronico.Classes;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CaixaEletronico
{
    public partial class frmLogin : Form
    {
        private Singleton s;
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btAcessar_Click(object sender, EventArgs e)
        {
            string conta = tbConta.Text;
            Conta c = s.contas.Find(contas => contas.Numero == conta);
            if (c != null)
            {
                frmTelaP frmTelaP = new frmTelaP(c); 
                frmTelaP.Show();
                this.Hide();
            }
            else
                MessageBox.Show("Conta não existente!");
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            s = Singleton.Instance;
        }
    }
}
