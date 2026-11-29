using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ARD
{
    public partial class Product_Select : Form
    {
        int categoryID;
        private Categories categoryForm;

        public Product_Select(int categoryID, Categories category)
        {
            InitializeComponent();
            this.categoryID = categoryID;
            this.categoryForm = category;

            loadProducts();

        }

        private class VariationOption
        {
            public int VariationID { get; set; }
            public string Brand { get; set; }
            public string Type { get; set; }
            public string Color { get; set; }
            public decimal Price { get; set; }
            public int Stock { get; set; }

            public override string ToString()
            {
                if (!string.IsNullOrWhiteSpace(Type))
                {
                    return Type;
                }

                if (!string.IsNullOrWhiteSpace(Brand))
                {
                    return Brand;
                }

                return Color;
            }
        }

        private class ProductCardControls
        {
            public ComboBox cmbColor { get; set; }
            public Label lblDetails { get; set; }
            public Label lblPrice { get; set; }
            public Label lblStock { get; set; }

            public Label lblQuantity { get; set; }
            public Label lblSubtotal { get; set; }

            public Button btnSubtract { get; set; }
            public Button btnAdd { get; set; }
            public Button btnAddToSelection { get; set; }

            public int Quantity { get; set; }
        }



        private void loadProducts()
        {
            flpProducts.Controls.Clear();

            Dictionary<int, ProductCardControls> productCards =
                new Dictionary<int, ProductCardControls>();

            using (MySqlConnection conn = new MySqlConnection("datasource = sql.freedb.tech; username = u_TVlCLM; password = e9aCYsYVYZra; database = freedb_WiKy9t5j"))
            {
                string query = @"
            SELECT
                P.PRODUCT_ID,
                P.PRODUCT_NAME,
                V.VARIATION_ID,
                V.BRAND,
                V.TYPE,
                V.COLOR,
                V.PRICE,
                V.STOCK,
                V.IMG_PATH,
                V.PRODUCT_STATUS
            FROM PRODUCTS P
            INNER JOIN VARIATIONS V
                ON P.PRODUCT_ID = V.PRODUCT_ID
            WHERE P.CATEGORY_ID = @CategoryID
            AND V.PRODUCT_STATUS = 'AVAILABLE'
            ORDER BY P.PRODUCT_ID, V.VARIATION_ID";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CategoryID", categoryID);

                    conn.Open();

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int productID = Convert.ToInt32(reader["PRODUCT_ID"]);
                            string productName = reader["PRODUCT_NAME"].ToString();

                            string brand = reader["BRAND"] == DBNull.Value
                                ? "" : reader["BRAND"].ToString();

                            string type = reader["TYPE"] == DBNull.Value
                                ? "" : reader["TYPE"].ToString();

                            string color = reader["COLOR"].ToString();

                            decimal price = Convert.ToDecimal(reader["PRICE"]);
                            int stock = Convert.ToInt32(reader["STOCK"]);

                            if (!productCards.ContainsKey(productID))
                            {
                                Panel card = new Panel();
                                card.Width = 230;
                                card.Height = 290;
                                card.BorderStyle = BorderStyle.FixedSingle;
                                card.Margin = new Padding(10);

                                Label lblName = new Label();
                                lblName.Text = productName;
                                lblName.Location = new Point(10, 10);
                                lblName.AutoSize = true;

                                Label lblDetails = new Label();
                                lblDetails.Location = new Point(10, 40);
                                lblDetails.AutoSize = true;

                                ComboBox cmbColor = new ComboBox();
                                cmbColor.Location = new Point(10, 85);
                                cmbColor.Width = 190;
                                cmbColor.DropDownStyle = ComboBoxStyle.DropDownList;
                                cmbColor.ForeColor = Color.Black;
                                cmbColor.BackColor = Color.White;

                                Label lblPrice = new Label();
                                lblPrice.Location = new Point(10, 125);
                                lblPrice.AutoSize = true;

                                Label lblStock = new Label();
                                lblStock.Location = new Point(10, 150);
                                lblStock.AutoSize = true;

                                Button btnSubtract = new Button();
                                btnSubtract.Text = "-";
                                btnSubtract.Location = new Point(10, 185);
                                btnSubtract.Size = new Size(35, 30);

                                Label lblQuantity = new Label();
                                lblQuantity.Text = "0";
                                lblQuantity.Location = new Point(60, 190);
                                lblQuantity.Size = new Size(40, 25);
                                lblQuantity.TextAlign = ContentAlignment.MiddleCenter;

                                Button btnAdd = new Button();
                                btnAdd.Text = "+";
                                btnAdd.Location = new Point(115, 185);
                                btnAdd.Size = new Size(35, 30);

                                Label lblSubtotal = new Label();
                                lblSubtotal.Text = "Subtotal: ₱0.00";
                                lblSubtotal.Location = new Point(10, 225);
                                lblSubtotal.AutoSize = true;

                                Button btnAddToSelection = new Button();
                                btnAddToSelection.Text = "Add to Selection";
                                btnAddToSelection.Location = new Point(10, 250);
                                btnAddToSelection.Size = new Size(190, 30);

                                ProductCardControls controls = new ProductCardControls();

                                controls.cmbColor = cmbColor;
                                controls.lblDetails = lblDetails;
                                controls.lblPrice = lblPrice;
                                controls.lblStock = lblStock;
                                controls.lblQuantity = lblQuantity;
                                controls.lblSubtotal = lblSubtotal;
                                controls.btnSubtract = btnSubtract;
                                controls.btnAdd = btnAdd;
                                controls.btnAddToSelection = btnAddToSelection;
                                controls.Quantity = 0;

                                // UPDATE DETAILS WHEN VARIATION CHANGES
                                cmbColor.SelectedIndexChanged += (s, e) =>
                                {
                                    VariationOption selected =
                                        cmbColor.SelectedItem as VariationOption;

                                    if (selected != null)
                                    {
                                        string details = "";

                                        if (!string.IsNullOrWhiteSpace(selected.Brand))
                                        {
                                            details += "Brand: " + selected.Brand;
                                        }

                                        if (!string.IsNullOrWhiteSpace(selected.Type))
                                        {
                                            if (details != "")
                                            {
                                                details += "\n";
                                            }

                                            details += "Type: " + selected.Type;
                                        }

                                        lblDetails.Text = details;

                                        lblPrice.Text =
                                            "Price: ₱" + selected.Price.ToString("N2");

                                        lblStock.Text = "Stock: " + selected.Stock;

                                        controls.Quantity = 0;
                                        lblQuantity.Text = "0";
                                        lblSubtotal.Text = "Subtotal: ₱0.00";
                                    }
                                };

                                // INCREASE QUANTITY
                                btnAdd.Click += (s, e) =>
                                {
                                    VariationOption selected =
                                        cmbColor.SelectedItem as VariationOption;

                                    if (selected != null &&
                                        controls.Quantity < selected.Stock)
                                    {
                                        controls.Quantity++;
                                        lblQuantity.Text = controls.Quantity.ToString();

                                        decimal subtotal =
                                            selected.Price * controls.Quantity;

                                        lblSubtotal.Text =
                                            "Subtotal: ₱" + subtotal.ToString("N2");

                                        int remainingStock = selected.Stock - controls.Quantity;

                                        lblStock.Text = "Stock: " + remainingStock;
                                    }
                                };

                                // DECREASE QUANTITY
                                btnSubtract.Click += (s, e) =>
                                {
                                    VariationOption selected =
                                        cmbColor.SelectedItem as VariationOption;

                                    if (selected != null && controls.Quantity > 0)
                                    {
                                        controls.Quantity--;
                                        lblQuantity.Text = controls.Quantity.ToString();

                                        decimal subtotal =
                                            selected.Price * controls.Quantity;

                                        lblSubtotal.Text =
                                            "Subtotal: ₱" + subtotal.ToString("N2");

                                        int remainingStock = selected.Stock - controls.Quantity;

                                        lblStock.Text = "Stock: " + remainingStock;
                                    }
                                };

                                // ADD TO SELECTION - INTEGRATION COMES IN PART 2
                                btnAddToSelection.Click += (s, e) =>
                                {
                                    if (cmbColor.SelectedItem == null)
                                    {
                                        MessageBox.Show("Please select a variation.");
                                        return;
                                    }

                                    if (controls.Quantity <= 0)
                                    {
                                        MessageBox.Show("Please select a quantity first.");
                                        return;
                                    }

                                    VariationOption selected =
                                        (VariationOption)cmbColor.SelectedItem;

                                    categoryForm.AddToCart(
                                        selected.VariationID,
                                        productName,
                                        selected.Brand,
                                        selected.Type,
                                        selected.Color,
                                        selected.Price,
                                        controls.Quantity,
                                        selected.Stock
                                    );
                                };

                                card.Controls.Add(lblName);
                                card.Controls.Add(lblDetails);
                                card.Controls.Add(cmbColor);
                                card.Controls.Add(lblPrice);
                                card.Controls.Add(lblStock);
                                card.Controls.Add(btnSubtract);
                                card.Controls.Add(lblQuantity);
                                card.Controls.Add(btnAdd);
                                card.Controls.Add(lblSubtotal);
                                card.Controls.Add(btnAddToSelection);

                                flpProducts.Controls.Add(card);

                                productCards.Add(productID, controls);
                            }

                            VariationOption option = new VariationOption();

                            option.VariationID =
                                Convert.ToInt32(reader["VARIATION_ID"]);

                            option.Brand = brand;
                            option.Type = type;
                            option.Color = color;
                            option.Price = price;
                            option.Stock = stock;

                            productCards[productID].cmbColor.Items.Add(option);
                        }
                    }
                }
            }

            // SELECT THE FIRST VARIATION FOR EACH PRODUCT
            foreach (ProductCardControls controls in productCards.Values)
            {
                if (controls.cmbColor.Items.Count > 0)
                {
                    controls.cmbColor.SelectedIndex = 0;
                }
            }
        }

    }
}
