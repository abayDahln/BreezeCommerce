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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            loadData();
        }

        public void loadData()
        {
            dgv1.Rows.Clear();
            var a = new DataClasses1DataContext();
            var b = a.MsProducts.Where(x => x.ProductName.Contains(tbsearch.Text) || x.ProductCategory.Contains(tbsearch.Text));

            foreach (var i in b)
            {
                dgv1.Rows.Add(i.Id, i.ProductName, i.ProductCategory, i.Price, i.Price.ToString("C").Replace(",00", ""), i.Stock);
            }
        }

        private void dgv1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                if (e.ColumnIndex == 6)
                {
                    Form4 f = new Form4(this, true, int.Parse(dgv1.Rows[e.RowIndex].Cells[0].Value.ToString()));
                    f.ShowDialog();
                }
                if (e.ColumnIndex == 7)
                {
                    if (MessageBox.Show("Are you sure for delete this Product?", "Delete Product", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
                    {
                        var a = new DataClasses1DataContext();
                        var b = a.MsProducts.Where(x => x.Id == int.Parse(dgv1.Rows[e.RowIndex].Cells[0].Value.ToString())).FirstOrDefault();
                        a.MsProducts.DeleteOnSubmit(b);
                        a.SubmitChanges();
                        MessageBox.Show("delete product success");
                        loadData();
                    }
                }
            }
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            Form4 f = new Form4(this, false, 0);
            f.ShowDialog();
        }

        private void tbsearch_TextChanged(object sender, EventArgs e)
        {
            loadData();
        }
    }
}
