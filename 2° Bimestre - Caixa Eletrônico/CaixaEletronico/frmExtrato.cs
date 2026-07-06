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
    public partial class frmExtrato : Form
    {
        private Singleton s;
        Conta c;

        public frmExtrato(Conta c)
        {
            InitializeComponent();
            this.c = c;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frmExtrato_Load(object sender, EventArgs e)
        {
            var data = new BindingSource();
            data.DataSource = c.Transacoes;
            dgvExtrato.DataSource = data;
        }

        private void btVoltar_Click(object sender, EventArgs e)
        {
            frmTelaP f = new frmTelaP(c);
            f.Show();
            this.Hide();
        }
    }
}
