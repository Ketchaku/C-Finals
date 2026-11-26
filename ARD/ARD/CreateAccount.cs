using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ARD
{
    public partial class CreateAccount : Form
    {
        public CreateAccount()
        {
            InitializeComponent();
            txtboxRegUsername.Focus();
        }

        private void btnReturnLogin_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
