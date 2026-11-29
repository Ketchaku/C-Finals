namespace ARD
{
    partial class Categories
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Categories));
            btnHome = new Button();
            button1 = new Button();
            btnCleaningKit = new Button();
            btnFilters = new Button();
            btnContainers = new Button();
            btnSeals = new Button();
            btnEquipment = new Button();
            dataGridView1 = new DataGridView();
            btnProceedCart = new Button();
            lblGrandTotal = new Label();
            Variation_ID = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            Brand = new DataGridViewTextBoxColumn();
            Type = new DataGridViewTextBoxColumn();
            Color = new DataGridViewTextBoxColumn();
            Price = new DataGridViewTextBoxColumn();
            Quantity = new DataGridViewTextBoxColumn();
            Subtotal = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnHome
            // 
            btnHome.BackColor = System.Drawing.Color.FromArgb(56, 182, 255);
            btnHome.BackgroundImage = (Image)resources.GetObject("btnHome.BackgroundImage");
            btnHome.BackgroundImageLayout = ImageLayout.Stretch;
            btnHome.FlatStyle = FlatStyle.Popup;
            btnHome.Location = new Point(39, 19);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(69, 55);
            btnHome.TabIndex = 0;
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
            // 
            // button1
            // 
            button1.Location = new Point(430, 885);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 1;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // btnCleaningKit
            // 
            btnCleaningKit.Location = new Point(12, 111);
            btnCleaningKit.Name = "btnCleaningKit";
            btnCleaningKit.Size = new Size(216, 193);
            btnCleaningKit.TabIndex = 2;
            btnCleaningKit.Text = "CLEANING KIT";
            btnCleaningKit.UseVisualStyleBackColor = true;
            btnCleaningKit.Click += btnCleaningKit_Click;
            // 
            // btnFilters
            // 
            btnFilters.Location = new Point(251, 340);
            btnFilters.Name = "btnFilters";
            btnFilters.Size = new Size(216, 193);
            btnFilters.TabIndex = 3;
            btnFilters.Text = "FILTERS";
            btnFilters.UseVisualStyleBackColor = true;
            // 
            // btnContainers
            // 
            btnContainers.Location = new Point(251, 561);
            btnContainers.Name = "btnContainers";
            btnContainers.Size = new Size(216, 193);
            btnContainers.TabIndex = 4;
            btnContainers.Text = "CONTAINERS";
            btnContainers.UseVisualStyleBackColor = true;
            // 
            // btnSeals
            // 
            btnSeals.Location = new Point(12, 327);
            btnSeals.Name = "btnSeals";
            btnSeals.Size = new Size(216, 193);
            btnSeals.TabIndex = 5;
            btnSeals.Text = "SEALS";
            btnSeals.UseVisualStyleBackColor = true;
            // 
            // btnEquipment
            // 
            btnEquipment.Location = new Point(12, 551);
            btnEquipment.Name = "btnEquipment";
            btnEquipment.Size = new Size(216, 193);
            btnEquipment.TabIndex = 6;
            btnEquipment.Text = "EQUIPMENT";
            btnEquipment.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Variation_ID, Column1, Brand, Type, Color, Price, Quantity, Subtotal });
            dataGridView1.Location = new Point(503, 111);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(830, 583);
            dataGridView1.TabIndex = 7;
            // 
            // btnProceedCart
            // 
            btnProceedCart.Location = new Point(816, 729);
            btnProceedCart.Name = "btnProceedCart";
            btnProceedCart.Size = new Size(216, 44);
            btnProceedCart.TabIndex = 8;
            btnProceedCart.Text = "Proceed to Cart";
            btnProceedCart.UseVisualStyleBackColor = true;
            btnProceedCart.Click += btnProceedCart_Click;
            // 
            // lblGrandTotal
            // 
            lblGrandTotal.AutoSize = true;
            lblGrandTotal.BackColor = System.Drawing.Color.White;
            lblGrandTotal.FlatStyle = FlatStyle.Popup;
            lblGrandTotal.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGrandTotal.Location = new Point(1124, 707);
            lblGrandTotal.Name = "lblGrandTotal";
            lblGrandTotal.Size = new Size(115, 25);
            lblGrandTotal.TabIndex = 9;
            lblGrandTotal.Text = "Grand Total:";
            // 
            // Variation_ID
            // 
            Variation_ID.HeaderText = "Variation ID";
            Variation_ID.Name = "Variation_ID";
            // 
            // Column1
            // 
            Column1.HeaderText = "Product Name";
            Column1.Name = "Column1";
            // 
            // Brand
            // 
            Brand.HeaderText = "Brand";
            Brand.Name = "Brand";
            // 
            // Type
            // 
            Type.HeaderText = "Type";
            Type.Name = "Type";
            // 
            // Color
            // 
            Color.HeaderText = "Color";
            Color.Name = "Color";
            // 
            // Price
            // 
            Price.HeaderText = "Price";
            Price.Name = "Price";
            // 
            // Quantity
            // 
            Quantity.HeaderText = "Quantity";
            Quantity.Name = "Quantity";
            // 
            // Subtotal
            // 
            Subtotal.HeaderText = "Subtotal";
            Subtotal.Name = "Subtotal";
            // 
            // Categories
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.SHOP;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1344, 796);
            Controls.Add(lblGrandTotal);
            Controls.Add(btnProceedCart);
            Controls.Add(dataGridView1);
            Controls.Add(btnEquipment);
            Controls.Add(btnSeals);
            Controls.Add(btnContainers);
            Controls.Add(btnFilters);
            Controls.Add(btnCleaningKit);
            Controls.Add(button1);
            Controls.Add(btnHome);
            Name = "Categories";
            Text = "Categories";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnHome;
        private Button button1;
        private Button btnCleaningKit;
        private Button btnFilters;
        private Button btnContainers;
        private Button btnSeals;
        private Button btnEquipment;
        private DataGridView dataGridView1;
        private Button btnProceedCart;
        private Label lblGrandTotal;
        private DataGridViewTextBoxColumn Variation_ID;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Brand;
        private DataGridViewTextBoxColumn Type;
        private DataGridViewTextBoxColumn Color;
        private DataGridViewTextBoxColumn Price;
        private DataGridViewTextBoxColumn Quantity;
        private DataGridViewTextBoxColumn Subtotal;
    }
}