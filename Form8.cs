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
    public partial class Form8 : Form
    {
        public Form8()
        {
            InitializeComponent();
        }

        private void Form8_Load(object sender, EventArgs e)
        {
            loadData();
        }

        private void loadData()
        {
            dgv1.Rows.Clear();

            var a = new DataClasses1DataContext();
            var b = a.TrOrders.Where(x => x.CustomerUserId == Class1.userID).Select(x => new
            {
                x.Id,
                x.OrderDate,
                name = x.MsUserAuth.FullName,
                x.PaymentVia,
                totalProduct = x.TrOrderDetails.Count,
                totalPrice = x.TotalPrice,
            }).ToList();

            foreach (var i in b)
            {

                dgv1.Rows.Add(i.Id, i.OrderDate.ToString("dddd dd MMM yyyy HH:mm:ss tt"), i.name, i.PaymentVia, i.totalProduct, i.totalPrice.ToString("C").Replace(",00", ""));
            }
        }

        private void dgv1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != 0)
            {

                if (e.ColumnIndex == 6)
                {
                    loadData2(e.RowIndex);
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
    }
}
