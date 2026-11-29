using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ARD
{
    public partial class User_Dashboard : Form
    {
        public User_Dashboard(string name, string stationName)
        {
            InitializeComponent();
            labelWelcome.Text = "Hello " + name + "!";
            labelName.Text = name;
            labelWaterStation.Text = stationName;
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Categories shop = new Categories();
            this.Hide();
            shop.ShowDialog();
            this.Show();
        }
    }
}
