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
    public partial class UserControl2 : UserControl
    {   
        Form7 f;
        public int productId;
        public int price;
        public int subtotal;
        public UserControl2(Form7 f)
        {
            InitializeComponent();
            this.f = f;
        }

        private void UserControl2_Load(object sender, EventArgs e)
        {

        }

        private void numstock_ValueChanged(object sender, EventArgs e)
        {
            var a = new DataClasses1DataContext();
            var b = a.MsProducts.Where(x => x.Id == productId).FirstOrDefault();
            var c = Class1.cart.Where(x => x.productId == productId).FirstOrDefault();
            if (b.Stock < numqty.Value)
            {
                MessageBox.Show("Qty cannot be higher than Stock");
                numqty.Value = c.qty;
            }
            else
            {
                c.qty = (int)numqty.Value;
                c.subtotal = (int)numqty.Value * c.price;
                lblsubtotal.Text = c.subtotal.ToString("C").Replace(",00", "");
                f.loadTotal();
            }
            
        }


        private void btnremove_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure for remove this product?", "remove product", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                Cart a = Class1.cart.Where(x => x.productId == productId).FirstOrDefault();
                Class1.cart.Remove(a);
                f.LoadData();
                f.f.loadData();
            }
        }
    }
}
