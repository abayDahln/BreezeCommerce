using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BreezeCommerce
{
    public partial class Form7 : Form
    {
        int totalP = 0;
        public Form5 f;
        public Form7(Form5 f)
        {
            InitializeComponent();
            this.f = f;
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            loadcb();
            LoadData();
        }

        private void loadcb()
        {
            cbpayment.Items.Clear();
            cbpayment.DataSource = new DataClasses1DataContext().TrOrders.Select(x =>x.PaymentVia).Distinct().ToList();
        }

        public void loadData2()
        {
            f.loadData();
        }

        public void LoadData()
        {
            flow.Controls.Clear();

            for (int i = 0; i < Class1.cart.Count; i++)
            {
                UserControl2 us = new UserControl2(this);
                us.productId = Class1.cart[i].productId;
                us.lblname.Text = Class1.cart[i].name;
                us.lblprice.Text = Class1.cart[i].price.ToString("C").Replace(",00", "");
                us.price = Class1.cart[i].price;
                us.numqty.Value = Class1.cart[i].qty;
                us.subtotal = Class1.cart[i].subtotal;
                us.lblsubtotal.Text = Class1.cart[i].subtotal.ToString("C").Replace(",00", "");



                flow.Controls.Add(us);
            }
            loadTotal();
        }

        public void loadTotal()
        {
            int totalPrice = 0;
            for (int i = 0; i < Class1.cart.Count; i++)
            {
                totalPrice = totalPrice + Class1.cart[i].subtotal;
            }
            totalP = totalPrice;
            lbltotal.Text = totalPrice.ToString("C").Replace(",00", "");
        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                var a = new DataClasses1DataContext();
                TrOrder b = new TrOrder();
                b.CustomerUserId = Class1.userID;
                b.OrderDate = DateTime.Now;
                b.PaymentVia = cbpayment.Text;
                b.TotalPrice = totalP;
                a.TrOrders.InsertOnSubmit(b);
                a.SubmitChanges();
                for (int i = 0; i < Class1.cart.Count; i++)
                {
                    TrOrderDetail c = new TrOrderDetail();
                    c.OrderId = b.Id;
                    c.ProductId = Class1.cart[i].productId;
                    c.TotalQty = Class1.cart[i].qty;
                    c.SubTotal = Class1.cart[i].subtotal;
                    a.TrOrderDetails.InsertOnSubmit(c);
                    a.SubmitChanges();

                    MsProduct d = a.MsProducts.Where(x => x.Id == Class1.cart[i].productId).FirstOrDefault();
                    d.Stock = d.Stock - Class1.cart[i].qty;
                    a.SubmitChanges();

                }
                MessageBox.Show("Order Completed!");
                Class1.cart.Clear();
                f.loadData();
                this.Close();

            }
        }

        private bool validate()
        {
            if (Class1.cart.Count == 0)
            {
                MessageBox.Show("Cart Data list cannot be empty.");
                return false;
            }
            else if (cbpayment.SelectedIndex == -1)
            {
                MessageBox.Show("Invalid Payment Type");
                return false;
            }
            else
            {
                return true;
            }
        }
    }
}
