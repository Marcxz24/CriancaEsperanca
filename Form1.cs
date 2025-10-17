using System.Globalization;

namespace Criança_Esperança
{
    public partial class FrmCriancaEsperanca : Form
    {
        double outrosValores = 0;

        public FrmCriancaEsperanca()
        {
            InitializeComponent();
        }

        private void btnSairPrograma_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnValor1_Click(object sender, EventArgs e)
        {
            double valor1 = 10;

            txtValorDoado.Text = valor1.ToString("C");
        }

        private void btnValor2_Click(object sender, EventArgs e)
        {
            double valor2 = 20;

            txtValorDoado.Text = valor2.ToString("C");
        }

        private void btnValor3_Click(object sender, EventArgs e)
        {
            double valor3 = 30;
            
            txtValorDoado.Text = valor3.ToString("C");
        }

        private void btnValor4_Click(object sender, EventArgs e)
        {
            double valor4 = 40;

            txtValorDoado.Text = valor4.ToString("C");
        }

        private void btnValor5_Click(object sender, EventArgs e)
        {
            double valor5 = 50;

            txtValorDoado.Text = valor5.ToString("C");
        }

        private void txtOutrosValores_TextChanged(object sender, EventArgs e)
        {
            
            if (string.IsNullOrEmpty(txtOutrosValores.Text))
            {
                txtValorDoado.Clear();
                return;
            }

            string valorDigitado = txtOutrosValores.Text;

            if (double.TryParse(valorDigitado, out outrosValores))
            {
                txtValorDoado.Text = outrosValores.ToString("C");
            }
            else
            {
                MessageBox.Show("Digite Apenas Números Válidos nos Campos!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtValorDoado.Clear();
            txtOutrosValores.Clear();
        }
    }
}
