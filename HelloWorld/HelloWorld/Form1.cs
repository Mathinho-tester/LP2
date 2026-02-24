namespace HelloWorld
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btEnviar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text;
            if (!string.IsNullOrWhiteSpace(nome))
            {
                MessageBox.Show($"Olá, {nome}!");
            }
            else
            {
                MessageBox.Show("Coloque seu nome no bloco de texto!!");
            }
        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
