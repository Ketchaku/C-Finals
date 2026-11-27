using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace ARD
{
    public partial class CreateAccount : Form
    {
        public CreateAccount()
        {
            InitializeComponent();
        }

        private void btnReturnLogin_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            string username = txtboxRegUsername.Text;
            string stationName = txtboxStationName.Text;
            string address = txtboxAddress.Text;
            string contactNumber = txtboxRegNumber.Text.Trim();
            string password = txtboxCreatePass.Text;
            string confirmPassword = txtboxConfirmPass.Text;

            if (username == "" || stationName == "" || address == "" || contactNumber == "" || password == "" || confirmPassword == "")
            {
                MessageBox.Show("Please fill in the required fields!");
                return;
            }

            if (password.Length < 8 || !Regex.IsMatch(password, @"\d") || !Regex.IsMatch(password, @"[^a-zA-Z0-9]")) {
                MessageBox.Show("Passwords do not meet the requirements!");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match!");
                return;
            }

            if (!contactNumber.All(char.IsDigit) || !(contactNumber.Length == 11 && contactNumber.StartsWith("09") ||
                contactNumber.Length == 12 && contactNumber.StartsWith("639") || 
                contactNumber.Length == 11 && contactNumber.StartsWith("632") ||
                contactNumber.Length == 10 && contactNumber.StartsWith("02")))  {
                MessageBox.Show("Please enter a valid cellphone or landline contact number!");
                return;
            }

            string conStr = "datasource = sql.freedb.tech; username = u_TVlCLM; password = e9aCYsYVYZra; database = freedb_WiKy9t5j";
            MySqlConnection conn = new MySqlConnection(conStr);
            MySqlCommand cmd = new MySqlCommand(
                "INSERT INTO CUSTOMERS (USERNAME, WATER_STATION_NAME, ADDRESS, CONTACT_NUMBER, PASSWORD)" +
                "VALUES (@username, @stationName, @address, @contactNumber, @password);", conn);
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@stationName", stationName);
            cmd.Parameters.AddWithValue("@address", address);
            cmd.Parameters.AddWithValue("@contactNumber", contactNumber);
            cmd.Parameters.AddWithValue("@password", password);

            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Account created successfully!");
                this.Close();
            } catch (Exception c) {
                conn.Close();
                if (c.Message.Contains("USERNAME"))
                {
                    MessageBox.Show("That username is already taken!");
                } else if (c.Message.Contains("CONTACT_NUMBER")) {
                    MessageBox.Show("That phone number is already registered!");
                } else {
                    MessageBox.Show(c.Message);
                }
            }
        }
    }
}
