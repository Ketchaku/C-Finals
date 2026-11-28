namespace ARD
{
    partial class User_Dashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(User_Dashboard));
            btnLogOut = new Button();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            pictureBox1 = new PictureBox();
            labelWelcome = new Label();
            button5 = new Button();
            labelName = new Label();
            labelWaterStation = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnLogOut
            // 
            btnLogOut.BackColor = Color.Red;
            btnLogOut.FlatStyle = FlatStyle.Popup;
            btnLogOut.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogOut.ForeColor = SystemColors.ControlLightLight;
            btnLogOut.Location = new Point(28, 607);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(231, 43);
            btnLogOut.TabIndex = 0;
            btnLogOut.Text = "Log Out";
            btnLogOut.UseVisualStyleBackColor = false;
            btnLogOut.Click += btnLogOut_Click;
            // 
            // button1
            // 
            button1.BackgroundImage = Properties.Resources.dash;
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Location = new Point(28, 231);
            button1.Name = "button1";
            button1.Size = new Size(231, 55);
            button1.TabIndex = 1;
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.BackgroundImage = (Image)resources.GetObject("button2.BackgroundImage");
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button2.FlatStyle = FlatStyle.Popup;
            button2.Location = new Point(28, 324);
            button2.Name = "button2";
            button2.Size = new Size(231, 55);
            button2.TabIndex = 2;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackgroundImage = (Image)resources.GetObject("button3.BackgroundImage");
            button3.BackgroundImageLayout = ImageLayout.Stretch;
            button3.FlatStyle = FlatStyle.Popup;
            button3.Location = new Point(28, 421);
            button3.Name = "button3";
            button3.Size = new Size(231, 55);
            button3.TabIndex = 3;
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.BackgroundImage = (Image)resources.GetObject("button4.BackgroundImage");
            button4.BackgroundImageLayout = ImageLayout.Stretch;
            button4.FlatStyle = FlatStyle.Popup;
            button4.Location = new Point(28, 515);
            button4.Name = "button4";
            button4.Size = new Size(231, 55);
            button4.TabIndex = 4;
            button4.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(1051, 455);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(176, 115);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // labelWelcome
            // 
            labelWelcome.BackColor = Color.FromArgb(56, 182, 255);
            labelWelcome.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelWelcome.ForeColor = SystemColors.ControlLightLight;
            labelWelcome.Location = new Point(329, 46);
            labelWelcome.Name = "labelWelcome";
            labelWelcome.Size = new Size(898, 112);
            labelWelcome.TabIndex = 6;
            labelWelcome.Text = "hello name";
            labelWelcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button5
            // 
            button5.BackgroundImage = (Image)resources.GetObject("button5.BackgroundImage");
            button5.BackgroundImageLayout = ImageLayout.Stretch;
            button5.FlatStyle = FlatStyle.Popup;
            button5.Location = new Point(76, 22);
            button5.Name = "button5";
            button5.Size = new Size(141, 124);
            button5.TabIndex = 7;
            button5.UseVisualStyleBackColor = true;
            // 
            // labelName
            // 
            labelName.BackColor = Color.FromArgb(56, 182, 255);
            labelName.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelName.ForeColor = SystemColors.ControlLightLight;
            labelName.Location = new Point(76, 149);
            labelName.Name = "labelName";
            labelName.Size = new Size(141, 34);
            labelName.TabIndex = 8;
            labelName.Text = "name";
            labelName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelWaterStation
            // 
            labelWaterStation.BackColor = Color.FromArgb(56, 182, 255);
            labelWaterStation.CausesValidation = false;
            labelWaterStation.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelWaterStation.ForeColor = SystemColors.ControlLightLight;
            labelWaterStation.Location = new Point(76, 183);
            labelWaterStation.Name = "labelWaterStation";
            labelWaterStation.Size = new Size(141, 33);
            labelWaterStation.TabIndex = 9;
            labelWaterStation.Text = "water station";
            labelWaterStation.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // User_Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1264, 681);
            Controls.Add(labelWaterStation);
            Controls.Add(labelName);
            Controls.Add(button5);
            Controls.Add(labelWelcome);
            Controls.Add(pictureBox1);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(btnLogOut);
            Name = "User_Dashboard";
            Text = "User_Dashboard";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnLogOut;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private PictureBox pictureBox1;
        private Label labelWelcome;
        private Button button5;
        private Label labelName;
        private Label labelWaterStation;
    }
}