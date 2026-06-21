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
    public partial class Form2 : Form
    {
        int r = -1;
        public Form2()
        {
            InitializeComponent();
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.Show();
            this.Hide();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            lblemail.Text = Class1.email;
            loadData();
        }

        private void loadData()
        {
            dgv1.Rows.Clear();

            var a = new DataClasses1DataContext();
            var b = a.TrOrders.Select(x => new
            {
                x.Id,
                x.OrderDate,
                name = x.MsUserAuth.FullName,
                x.PaymentVia,
                totalProduct = x.TrOrderDetails.Count,
                totalPrice = x.TotalPrice,
            }).ToList();

            int cash = 0;
            int Ewallet = 0;
            foreach (var i in b)
            {
                if (i.PaymentVia == "Cash")
                {
                    cash = cash+1;
                }
                else
                {
                    Ewallet = Ewallet+1;
                }

                dgv1.Rows.Add(i.Id, i.OrderDate.ToString("dddd dd MMM yyyy HH:mm:ss tt"), i.name, i.PaymentVia, i.totalProduct, i.totalPrice.ToString("C").Replace(",00", ""));
            }

            lblcash.Text = cash.ToString();
            lblwallet.Text = Ewallet.ToString();

        }

        private void dgv1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            r = e.RowIndex;

            if (e.RowIndex != 0)
            {
                
                if (e.ColumnIndex == 6)
                {
                    loadData2(r);
                }
                
            }
            else
            {
                dgv2.Rows.Clear();
            }
        }

        private void loadData2(int r)
        {
            dgv2.Rows.Clear();
            var a = new DataClasses1DataContext();

            var b = a.TrOrderDetails.Where(x => x.OrderId == int.Parse(dgv1.Rows[r].Cells[0].Value.ToString()));
            foreach (var i in b)
            {
                dgv2.Rows.Add(i.MsProduct.ProductName, i.MsProduct.ProductCategory, i.MsProduct.Price.ToString("C").Replace(",00", ""), i.TotalQty, i.SubTotal.ToString("C").Replace(",00", ""));
            }

        }

        private void btnmanage_Click(object sender, EventArgs e)
        {
            Form3 f = new Form3();
            f.Show();
            this.Hide();
        }
    }
}
