namespace fisicaapp2._0top
{
    public partial class FisicaApp : Form
    {
        public FisicaApp()
        {
            InitializeComponent();
        }


        decimal calcVM(decimal s, decimal t)
        {
            return s / t;
        }

        decimal calcAcel(decimal v, decimal t)
        {
            return v / t;
        }

        decimal calcMU(decimal s0, decimal v, decimal t)
        {
            return s0 + v * t;
        }

        string calcTorr(decimal v0, decimal a, decimal s)
        {
            double vQuad = (double) (Math.Pow((double)v0, 2) + 2 * (double)(a * s)); //se o valor de 2*a*s for um numero negativo com módulo maior que v² acaba dando uma raiz negativa e quebra TUDO!!! separei a fórmula em 2 partes para poder fazer verificação de dados
            if (vQuad > 0) //if para verificar se dará raiz positiva, negativa ou igual a 0
                return Math.Sqrt(vQuad).ToString("0.00") + " m/s";
            else if (vQuad == 0)
                return "0,00 m/s"; //raiz quadrada de 0 é igual a 0
            else
                return "Raiz quadrada de valor negativo. Sem resultado.";
        }



        private void btCalcular_Click(object sender, EventArgs e)
        {
            if (rbVM.Checked)
                lblRes.Text = calcVM(numEntrada1.Value, numEntrada2.Value).ToString("0.00") + " m/s";
            else if (rbAcel.Checked)
                lblRes.Text = calcAcel(numEntrada1.Value, numEntrada2.Value).ToString("0.00") + " m/s²";
            else if (rbMU.Checked)
                lblRes.Text = calcMU(numEntrada1.Value, numEntrada2.Value, numEntrada3.Value).ToString("0.00") + " m";
            else
                lblRes.Text = calcTorr(numEntrada1.Value, numEntrada2.Value, numEntrada3.Value);
                
        }



        private void numEntrada2_ValueChanged(object sender, EventArgs e)
        {
            if (rbVM.Checked || rbAcel.Checked) //consistência de dados para não ocorrer divisão por 0
                if (numEntrada2.Value == 0)
                    btCalcular.Enabled = false;
                else
                    btCalcular.Enabled = true;
        }

        private void rbVM_Click(object sender, EventArgs e)
        {
            if (numEntrada2.Value == 0)
                btCalcular.Enabled = false; //para que não haja transferência de enabled caso o valor da entrada for 0 e o usuário mudar do mu/torr para a vm
            numEntrada2.Minimum = 0; //tempo negativo não existe!!!
            lblEntrada1.Text = "Espaço:";
            lblEntrada2.Text = "Tempo:";
            lblEntrada3.Visible = false;
            numEntrada3.Visible = false;
        }

        private void rbAcel_Click(object sender, EventArgs e)
        {
            if (numEntrada2.Value == 0)
                btCalcular.Enabled = false; //mesma situação que o if do rbVM_Click
            numEntrada2.Minimum = 0; //tempo negativo não existe!!!
            lblEntrada1.Text = "Velocidade:";
            lblEntrada2.Text = "Tempo:";
            lblEntrada3.Visible = false;
            numEntrada3.Visible = false;
        }

        private void rbMU_Click(object sender, EventArgs e)
        {
            btCalcular.Enabled = true; //nenhuma consistência de dados necessária para mu
            numEntrada2.Minimum = -10000; //numentrada2 deixa de representar tempo. pode ir pros negativos!!!
            numEntrada3.Minimum = 0; //tempo negativo não existe!!!
            lblEntrada3.Visible = true;
            numEntrada3.Visible = true;
            lblEntrada1.Text = "Espaço inicial:";
            lblEntrada2.Text = "Velocidade:";
            lblEntrada3.Text = "Tempo:";
        }

        private void rbTorr_Click(object sender, EventArgs e)
        {
            btCalcular.Enabled = true; //nenhuma consistência de dados necessária para torricelli
            numEntrada2.Minimum = -10000; //numentrada2 deixa de representar tempo. pode ir pros negativos!!!
            numEntrada3.Minimum = -10000; //numentrada3 deixa de representar tempo. pode ir pros negativos!!!
            lblEntrada3.Visible = true;
            numEntrada3.Visible = true;
            lblEntrada1.Text = "Velocidade inicial:";
            lblEntrada2.Text = "Aceleração:";
            lblEntrada3.Text = "Espaço:";
        }
    }
}
