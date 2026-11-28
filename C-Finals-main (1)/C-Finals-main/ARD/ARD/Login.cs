using Microsoft.VisualBasic.ApplicationServices;
using MySql.Data;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Linq;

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
            string username = txtboxUser.Text;
            string password = txtboxPassword.Text;
            if (username == "" || password == "") {
                MessageBox.Show("Please enter your username and password.");
                return;
            }

            string conStr = "datasource = sql.freedb.tech; username = u_TVlCLM; password = e9aCYsYVYZra; database = freedb_WiKy9t5j";
            MySqlConnection conn = new MySqlConnection(conStr);
            DataTable CUSTOMERS = new DataTable();
            MySqlCommand cmd = new MySqlCommand("SELECT * FROM CUSTOMERS WHERE (USERNAME = '" + username + "' OR CONTACT_NUMBER = '" + username + "') " +
                "AND PASSWORD = '" + password + "';", conn);

            try
            {
                conn.Open();
                MySqlDataReader reader = cmd.ExecuteReader();
                CUSTOMERS.Load(reader);
                conn.Close();
            } catch (Exception c) {
                conn.Close();
                MessageBox.Show(c.Message);
                return;
            }

            if (CUSTOMERS.Rows.Count == 1)
            {
                   string name = CUSTOMERS.Rows[0]["USERNAME"].ToString();
                   string stationName = CUSTOMERS.Rows[0]["WATER_STATION_NAME"].ToString();
                   User_Dashboard user = new User_Dashboard(name, stationName);
                   this.Hide();
                   user.ShowDialog();
                   this.Show();

                txtboxUser.Text = "";
                txtboxPassword.Text = "";

            } else
            {
                MessageBox.Show("Wrong username or password!");
            }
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

        private void txtboxNumber_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
