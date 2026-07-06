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

namespace CaixaEletronico
{
    public partial class frmAdm : Form
    {
        private Singleton s;
        public frmAdm()
        {
            InitializeComponent();
        }

        private void frmAdm_Load(object sender, EventArgs e)
        {
            s = Singleton.Instance;

            Recarregar();
            LimparCampos();
        }

        public void Recarregar()
        {
            var data = new BindingSource();
            data.DataSource = s.contas;
            dgvContas.DataSource = data;
        }

        private void btVoltar_Click(object sender, EventArgs e)
        {
            frmInicial f = new frmInicial();
            f.Show();
            this.Hide();
        }

        private void btCadastrar_Click(object sender, EventArgs e)
        {
            string numero = txtNumero.Text;
            Conta c = s.contas.Find(conta => conta.Numero == numero);
            if (c != null)
                MessageBox.Show("Conta já cadastrada!");
            else
            {
                if (cbxTipo.SelectedIndex == 0)
                {
                    CCorrente conta = new CCorrente(numero, (double)numLimite.Value);
                    conta.Especial = chbEspecial.Checked;
                    s.contas.Add(conta);
                }
                else
                {
                    CPoupanca conta = new CPoupanca(numero);
                    s.contas.Add(conta);
                }
                MessageBox.Show("Conta cadastrada com sucesso!");
                Recarregar();
                LimparCampos();
            }

        }

        public void LimparCampos()
        {
            txtNumero.Text = "";
            txtNumero.Enabled = true;
            cbxTipo.SelectedIndex = -1;
            cbxTipo.Enabled = true;
            numLimite.Value = 0;
            numSaldo.Value = 0;
            chbEspecial.Checked = false;
            chbStatus.Checked = true;

            btSalvar.Enabled = false;
            btExcluir.Enabled = false;
            btCadastrar.Enabled = true;
        }

        private void frmAdm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }



        private void dgvContas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int linha = dgvContas.SelectedCells[0].RowIndex;
                string numero = dgvContas.Rows[linha].Cells[0].Value + "";

                Conta conta = s.BuscarConta(numero);
                txtNumero.Text = conta.Numero;
                txtNumero.Enabled = false;
                numLimite.Value = (decimal)conta.Limite;
                numSaldo.Value = (decimal)conta.Saldo;
                cbxTipo.Enabled = false;
                chbStatus.Checked = conta.Status;

                if (conta is CCorrente cc)
                {
                    cbxTipo.SelectedIndex = 0;
                    chbEspecial.Checked = cc.Especial;
                }
                else
                {
                    cbxTipo.SelectedIndex = 1;
                }

                btCadastrar.Enabled = false;
                btSalvar.Enabled = true;
                btExcluir.Enabled = true;
            }
            catch (Exception ex) { }
        }

        private void btCancelar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void btSalvar_Click(object sender, EventArgs e)
        {
            Conta c = s.BuscarConta(txtNumero.Text);
            c.Limite = (double)numLimite.Value;
            if (c is CCorrente cc)
            {
                cc.Especial = chbEspecial.Checked;
            }
            MessageBox.Show("Alterado com sucesso!");
            LimparCampos();
        }

        private void btExcluir_Click(object sender, EventArgs e)
        {
            Conta c = s.BuscarConta(txtNumero.Text);
            DialogResult r = MessageBox.Show($"Deseja mesmo excluir a conta número {c.Numero}?", "CTiBank - Confirmação", MessageBoxButtons.YesNo);
            if (r == DialogResult.Yes)
            {
                c.Status = false;
                MessageBox.Show("Conta excluída com sucesso");
            }
            s.contas.Remove(c);
            Recarregar();
            LimparCampos();
        }
    }
}
