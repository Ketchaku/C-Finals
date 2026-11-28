namespace ARD
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            btnRegister = new Button();
            txtboxUser = new TextBox();
            txtboxPassword = new TextBox();
            btnLogin = new Button();
            chckboxShowPass = new CheckBox();
            SuspendLayout();
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.Green;
            btnRegister.BackgroundImageLayout = ImageLayout.None;
            btnRegister.FlatAppearance.BorderColor = Color.Green;
            btnRegister.FlatAppearance.MouseDownBackColor = Color.Green;
            btnRegister.FlatStyle = FlatStyle.Popup;
            btnRegister.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(550, 565);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(159, 34);
            btnRegister.TabIndex = 0;
            btnRegister.Text = "Create Account";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // txtboxUser
            // 
            txtboxUser.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtboxUser.Location = new Point(414, 232);
            txtboxUser.Name = "txtboxUser";
            txtboxUser.Size = new Size(432, 39);
            txtboxUser.TabIndex = 1;
            txtboxUser.TextChanged += txtboxNumber_TextChanged;
            // 
            // txtboxPassword
            // 
            txtboxPassword.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtboxPassword.Location = new Point(414, 340);
            txtboxPassword.Name = "txtboxPassword";
            txtboxPassword.Size = new Size(432, 39);
            txtboxPassword.TabIndex = 2;
            txtboxPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.Green;
            btnLogin.FlatAppearance.BorderColor = Color.Green;
            btnLogin.FlatAppearance.MouseDownBackColor = Color.Green;
            btnLogin.FlatStyle = FlatStyle.Popup;
            btnLogin.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(759, 405);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(87, 34);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // chckboxShowPass
            // 
            chckboxShowPass.AutoSize = true;
            chckboxShowPass.FlatStyle = FlatStyle.System;
            chckboxShowPass.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chckboxShowPass.ForeColor = Color.Black;
            chckboxShowPass.Location = new Point(414, 385);
            chckboxShowPass.Name = "chckboxShowPass";
            chckboxShowPass.Size = new Size(144, 26);
            chckboxShowPass.TabIndex = 4;
            chckboxShowPass.Text = "Show Password";
            chckboxShowPass.UseVisualStyleBackColor = true;
            chckboxShowPass.CheckedChanged += chckboxShowPass_CheckedChanged;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1264, 681);
            Controls.Add(chckboxShowPass);
            Controls.Add(btnLogin);
            Controls.Add(txtboxPassword);
            Controls.Add(txtboxUser);
            Controls.Add(btnRegister);
            MaximizeBox = false;
            Name = "LoginForm";
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRegister;
        private TextBox txtboxUser;
        private TextBox txtboxPassword;
        private Button btnLogin;
        private CheckBox chckboxShowPass;
    }
}
