namespace CaixaEletronico
{
    public partial class frmInicial : Form
    {
        public frmInicial()
        {
            InitializeComponent();
        }

        private void btAdm_Click(object sender, EventArgs e)
        {
            frmAdm f = new frmAdm();
            f.Show();
            this.Hide();
        }

        public void frmInicial_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btCaixa_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmLogin frmLogin = new frmLogin();
            frmLogin.Show();
        }
    }
}
