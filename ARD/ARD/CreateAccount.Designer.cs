namespace ARD
{
    partial class CreateAccount
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreateAccount));
            txtboxCreatePass = new TextBox();
            txtboxRegNumber = new TextBox();
            txtboxRegUsername = new TextBox();
            btnReturnLogin = new Button();
            btnCreateAccount = new Button();
            txtboxConfirmPass = new TextBox();
            SuspendLayout();
            // 
            // txtboxCreatePass
            // 
            txtboxCreatePass.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtboxCreatePass.Location = new Point(571, 349);
            txtboxCreatePass.Name = "txtboxCreatePass";
            txtboxCreatePass.Size = new Size(267, 35);
            txtboxCreatePass.TabIndex = 0;
            // 
            // txtboxRegNumber
            // 
            txtboxRegNumber.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtboxRegNumber.Location = new Point(571, 300);
            txtboxRegNumber.Name = "txtboxRegNumber";
            txtboxRegNumber.Size = new Size(267, 35);
            txtboxRegNumber.TabIndex = 1;
            // 
            // txtboxRegUsername
            // 
            txtboxRegUsername.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtboxRegUsername.Location = new Point(571, 251);
            txtboxRegUsername.Name = "txtboxRegUsername";
            txtboxRegUsername.Size = new Size(267, 35);
            txtboxRegUsername.TabIndex = 2;
            // 
            // btnReturnLogin
            // 
            btnReturnLogin.BackColor = Color.Red;
            btnReturnLogin.BackgroundImageLayout = ImageLayout.None;
            btnReturnLogin.FlatAppearance.BorderColor = Color.Red;
            btnReturnLogin.FlatAppearance.MouseDownBackColor = Color.Red;
            btnReturnLogin.FlatStyle = FlatStyle.Popup;
            btnReturnLogin.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReturnLogin.ForeColor = Color.White;
            btnReturnLogin.Location = new Point(571, 451);
            btnReturnLogin.Name = "btnReturnLogin";
            btnReturnLogin.Size = new Size(87, 34);
            btnReturnLogin.TabIndex = 5;
            btnReturnLogin.Text = "Back";
            btnReturnLogin.UseVisualStyleBackColor = false;
            btnReturnLogin.Click += btnReturnLogin_Click;
            // 
            // btnCreateAccount
            // 
            btnCreateAccount.BackColor = Color.Green;
            btnCreateAccount.BackgroundImageLayout = ImageLayout.None;
            btnCreateAccount.FlatAppearance.BorderColor = Color.Green;
            btnCreateAccount.FlatAppearance.MouseDownBackColor = Color.Green;
            btnCreateAccount.FlatStyle = FlatStyle.Popup;
            btnCreateAccount.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCreateAccount.ForeColor = Color.White;
            btnCreateAccount.Location = new Point(751, 451);
            btnCreateAccount.Name = "btnCreateAccount";
            btnCreateAccount.Size = new Size(87, 34);
            btnCreateAccount.TabIndex = 6;
            btnCreateAccount.Text = "Create";
            btnCreateAccount.UseVisualStyleBackColor = false;
            // 
            // txtboxConfirmPass
            // 
            txtboxConfirmPass.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtboxConfirmPass.Location = new Point(571, 399);
            txtboxConfirmPass.Name = "txtboxConfirmPass";
            txtboxConfirmPass.Size = new Size(267, 35);
            txtboxConfirmPass.TabIndex = 7;
            // 
            // CreateAccount
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1264, 681);
            Controls.Add(txtboxConfirmPass);
            Controls.Add(btnCreateAccount);
            Controls.Add(btnReturnLogin);
            Controls.Add(txtboxRegUsername);
            Controls.Add(txtboxRegNumber);
            Controls.Add(txtboxCreatePass);
            MaximizeBox = false;
            Name = "CreateAccount";
            Text = "CreateAccount";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtboxCreatePass;
        private TextBox txtboxRegNumber;
        private TextBox txtboxRegUsername;
        private Button btnLogin;
        private Button btnReturnLogin;
        private Button btnCreateAccount;
        private TextBox txtboxConfirmPass;
    }
}