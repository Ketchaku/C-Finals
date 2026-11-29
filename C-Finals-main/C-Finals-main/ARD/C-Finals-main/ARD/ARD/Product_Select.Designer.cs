namespace ARD
{
    partial class Product_Select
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Product_Select));
            btnHome = new Button();
            flpProducts = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.FromArgb(56, 182, 255);
            btnHome.BackgroundImage = (Image)resources.GetObject("btnHome.BackgroundImage");
            btnHome.BackgroundImageLayout = ImageLayout.Stretch;
            btnHome.FlatStyle = FlatStyle.Popup;
            btnHome.Location = new Point(39, 19);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(69, 55);
            btnHome.TabIndex = 1;
            btnHome.UseVisualStyleBackColor = false;
            // 
            // flpProducts
            // 
            flpProducts.AutoScroll = true;
            flpProducts.Location = new Point(0, 95);
            flpProducts.Name = "flpProducts";
            flpProducts.Size = new Size(1264, 587);
            flpProducts.TabIndex = 2;
            // 
            // Product_Select
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.SHOP;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1264, 681);
            Controls.Add(flpProducts);
            Controls.Add(btnHome);
            Name = "Product_Select";
            Text = "Product_Select";
            ResumeLayout(false);
        }

        #endregion

        private Button btnHome;
        private FlowLayoutPanel flpProducts;
    }
}