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
    public partial class Form5 : Form
    {
        public Form7 ff;
        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            lblemail.Text = Class1.email;
            loadData();
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.Show();
            this.Hide();
        }

        private void tbsearch_TextChanged(object sender, EventArgs e)
        {
            loadData();
        }

        public void loadData()
        {
            flow.Controls.Clear();

            var a = new DataClasses1DataContext();
            var b = a.MsProducts.Where(x => x.ProductName.Contains(tbsearch.Text) || x.ProductCategory.Contains(tbsearch.Text));
            foreach (var i in b)
            {


                UserControl1 us = new UserControl1(this, i.Id);
                us.lblname.Text = i.ProductName;
                us.lblcate.Text = i.ProductCategory;
                us.lblprice.Text = i.Price.ToString("C").Replace(",00", "");

                for (int j = 0; j < Class1.cart.Count; j++)
                {
                    if (i.Id == Class1.cart[j].productId)
                    {
                        us.btnadd.Enabled = false;
                        us.btnadd.Text = "Added";
                        us.BackColor = Color.LightSteelBlue;
                        us.ForeColor = Color.Black;
                    }
                }

                flow.Controls.Add(us);
            }
        }

        private void mycart_Click(object sender, EventArgs e)
        {
            Form7 f = new Form7(this);
            ff = f;
            f.Show();
        }

        private void orderlist_Click(object sender, EventArgs e)
        {
            Form8 f = new Form8();
            f.Show();
        }

        private void tbsearch_Click(object sender, EventArgs e)
        {
        }
    }
}
