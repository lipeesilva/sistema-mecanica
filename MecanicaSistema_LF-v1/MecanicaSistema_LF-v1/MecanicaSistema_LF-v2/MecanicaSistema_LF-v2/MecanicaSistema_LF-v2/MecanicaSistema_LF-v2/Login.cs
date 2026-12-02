namespace MecanicaSistema_MNR
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        private void btnLogar_Click(object sender, EventArgs e)
        {
            //Verificação se os campos combinam para autenticação
            if (txtLogin.Text == "11" && txtSenha.Text == "11")
            {
                //Instanciar a outra tela a ser aberta
                telaInicial menu = new telaInicial();

                //Ocultar a tela de login
                this.Hide();

                //Abrir a tela inicial, o Menu
                menu.ShowDialog();
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }

}
