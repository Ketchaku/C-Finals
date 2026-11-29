using MySql.Data.MySqlClient;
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
    public partial class Categories : Form
    {
        public Categories()
        {
            InitializeComponent();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnProceedCart_Click(object sender, EventArgs e)
        {

        }

        private void btnCleaningKit_Click(object sender, EventArgs e)
        {
            Product_Select select = new Product_Select(1, this);
            select.ShowDialog();
        }
        private class CartItem
        {
            public int VariationID { get; set; }
            public string ProductName { get; set; }
            public string Brand { get; set; }
            public string Type { get; set; }
            public string Color { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }
            public int Stock { get; set; }

            public decimal Subtotal
            {
                get { return Price * Quantity; }
            }
        }

        private void RefreshCart()
        {
            dataGridView1.Rows.Clear();

            decimal grandTotal = 0;

            foreach (CartItem item in cartItems)
            {
                decimal subtotal = item.Price * item.Quantity;

                dataGridView1.Rows.Add(
                    item.VariationID,
                    item.ProductName,
                    item.Brand,
                    item.Type,
                    item.Color,
                    item.Price.ToString("N2"),
                    item.Quantity,
                    subtotal.ToString("N2")
                );

                grandTotal += subtotal;
            }

            lblGrandTotal.Text = "₱" + grandTotal.ToString("N2");
        }

        public void AddToCart(int variationID, string productName,
        string brand, string type, string color,
        decimal price, int quantity, int stock)
        {
            CartItem existingItem = cartItems.Find(
                item => item.VariationID == variationID);

            if (existingItem != null)
            {
                if (existingItem.Quantity + quantity > stock)
                {
                    MessageBox.Show("Not enough stock available!");
                    return;
                }

                existingItem.Quantity += quantity;
            }
            else
            {
                if (quantity > stock)
                {
                    MessageBox.Show("Not enough stock available!");
                    return;
                }

                cartItems.Add(new CartItem
                {
                    VariationID = variationID,
                    ProductName = productName,
                    Brand = brand,
                    Type = type,
                    Color = color,
                    Price = price,
                    Quantity = quantity,
                    Stock = stock
                });
            }

            RefreshCart();
        }

        private List<CartItem> cartItems = new List<CartItem>();
    }
}
