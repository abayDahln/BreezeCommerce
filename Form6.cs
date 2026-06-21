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
    public partial class Form6 : Form
    {
        Form5 f;
        int productId;
        public Form6(Form5 f, int productId)
        {
            InitializeComponent();
            this.f = f;
            this.productId = productId;
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            loadData();
        }

        private void loadData()
        {
            var a = new DataClasses1DataContext();
            var b = a.MsProducts.Where(x => x.Id == productId).FirstOrDefault();
            if (b != null)
            {
                lblname.Text = b.ProductName;
                lblstock.Text = b.Stock.ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int stock = int.Parse(lblstock.Text);
            if (numqty.Value == 0)
            {
                MessageBox.Show("Qty cannot be 0.");
                return;
            }
            if (stock < numqty.Value)
            {
                MessageBox.Show("Qty cannot be higher than Stock.");
                return;
            }
            var a = new DataClasses1DataContext();
            var b = a.MsProducts.Where(x => x.Id == productId).FirstOrDefault();
            Cart cart = new Cart();

            cart.productId = productId;
            cart.name = b.ProductName;
            cart.price = (int)b.Price;
            cart.qty = (int)numqty.Value;
            cart.subtotal = cart.price * cart.qty;
            Class1.cart.Add(cart);

            MessageBox.Show("Add to cart success");
            f.loadData();
            if (f.ff != null)
            {
                f.ff.LoadData();
            }
            this.Close();

        }
    }
}
