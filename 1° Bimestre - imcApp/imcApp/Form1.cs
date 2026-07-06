using System.Runtime.InteropServices;

namespace imcApp
{
    public partial class imcCalc : Form
    {
        public imcCalc()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void numAltura_ValueChanged(object sender, EventArgs e)
        {
            if (numAltura.Value == 0)
                btCalcular.Enabled = false;
            else
                btCalcular.Enabled = true;
        }

        private void numPeso_ValueChanged(object sender, EventArgs e)
        {

        }

        decimal Imc(decimal h, decimal p)
        {
            if (p == 0)
                return 0;
            return p / (h * h);
        }

        string Classificacao(decimal imc)
        {
            double i = (double)imc;
            if (i == 0)
                return "Ser não corpóreo";
            if (i < 18.6)
                return "Abaixo do peso";
            if (i < 25)
                return "Peso ideal";
            if (i < 30)
                return "Levemente acima do peso";
            if (i < 35)
                return "Obesidade grau I";
            if (i < 40)
                return "Obesidade grau II";
            return "Obesidade grau III";
        }

        private void btCalcular_Click(object sender, EventArgs e)
        {
            decimal alt = numAltura.Value;
            decimal peso = numPeso.Value;
            decimal imc = Imc(alt, peso);
            lbShowRes.Text = imc.ToString("0.0");
            lbShowClass.Text = Classificacao(imc);
            pnlResultado.Visible = true;
        }

        private void lbShowClass_Click(object sender, EventArgs e)
        {

        }
    }
}
