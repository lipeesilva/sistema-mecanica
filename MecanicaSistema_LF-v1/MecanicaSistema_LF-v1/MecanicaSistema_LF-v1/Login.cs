namespace MecanicaSistema_LF_v1
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnLogar_Click(object sender, EventArgs e)
        {
            //Verificação para se os campos combina para autenticação
            if (txtLogin.Text == "Matheus" && txtSenha.Text == "Mathzz23_")
            {   
                //Instanciar a outra tela a ser aberta
                telaInicial menu = new telaInicial();

                //Ocultar a tela de login
                this.Hide();

                //Abrir a tela inicial, o Menu
                menu.ShowDialog();
            }
        }
    }
}
