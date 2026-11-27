using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ARD
{
    public partial class User_Dashboard : Form
    {
        public User_Dashboard(string name, string stationName)
        {
            InitializeComponent();
            labelWelcome.Text = "Putanginamo " + name + "!";
            labelName.Text = name;
            labelWaterStation.Text = stationName;
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
