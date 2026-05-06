namespace ParametrosValorRef
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void PorValor(double varA, double varB)
        {
            varA *= 2;
            varB *= 5;
        }

        private void PorReferencia(ref double varA, ref double varB)
        {
            varA *= 2;
            varB *= 5;
        }

        private void btnValor_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtVarA.Text, out var varA))
            {
                MessageBox.Show("Digite um valor válido para A.");
                txtVarA.Focus();
                return;
            }

            if (!double.TryParse(txtVarB.Text, out var varB))
            {
                MessageBox.Show("Digite um valor válido para B.");
                txtVarB.Focus();
                return;
            }

            PorValor(varA, varB);

            txtResA.Text = varA.ToString();
            txtResB.Text = varB.ToString();
        }

        private void btnRef_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtVarA.Text, out var varA))
            {
                MessageBox.Show("Digite um valor válido para A.");
                txtVarA.Focus();
                return;
            }

            if (!double.TryParse(txtVarB.Text, out var varB))
            {
                MessageBox.Show("Digite um valor válido para B.");
                txtVarB.Focus();
                return;
            }

            PorReferencia(ref varA, ref varB);

            txtResA.Text = varA.ToString();
            txtResB.Text = varB.ToString();
        }
    }
}
