namespace ARD
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            CreateAccount create = new CreateAccount();
            this.Hide();
            create.ShowDialog();
            this.Show();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            User_Dashboard dashboard = new User_Dashboard();
            this.Hide();
            dashboard.ShowDialog();
            this.Show();
        }

        private void chckboxShowPass_CheckedChanged(object sender, EventArgs e)
        {
            if (chckboxShowPass.Checked)
            {
                txtboxPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtboxPassword.UseSystemPasswordChar = true;
            }
        }
    }
}
