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
    public partial class Form4 : Form
    {
        Form3 f;
        bool isEdit;
        int productID;
        public Form4(Form3 f, bool isEdit, int productID)
        {
            InitializeComponent();
            this.f = f;
            this.isEdit = isEdit;
            this.productID = productID;
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            loadCb();
            if (isEdit)
            {
                this.Text = "Edit Product";
                btn.Text = "Edit";
                loadData();
            }
            else
            {
                this.Text = "Add New Product";
                btn.Text = "Insert";
            }
        }

        private void loadCb()
        {
            cbcate.Items.Clear();
            var a = new DataClasses1DataContext();
            var b = a.MsProducts.Select(x => x.ProductCategory).Distinct();
            cbcate.DataSource = b;
        }

        private void loadData()
        {
            var a = new DataClasses1DataContext();
            var b = a.MsProducts.Where(x => x.Id == productID).FirstOrDefault();
            if (b != null)
            {
                lblname.Text = b.ProductName;
                cbcate.Text = b.ProductCategory;

                lblprice.Text = b.Price.ToString();
                numstock.Value = b.Stock;
            }
        }

        private void btn_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                var a = new DataClasses1DataContext();
                if (isEdit)
                {
                    var b = a.MsProducts.Where(x => x.Id == productID).FirstOrDefault();
                    b.ProductName = lblname.Text;
                    b.ProductCategory = cbcate.Text;
                    b.Price = int.Parse(lblprice.Text);
                    b.Stock = (int)numstock.Value;
                    a.SubmitChanges();
                }
                else
                {
                    var b = new MsProduct();
                    b.ProductName = lblname.Text;
                    b.ProductCategory = cbcate.Text;
                    b.Price = int.Parse(lblprice.Text);
                    b.Stock = (int)numstock.Value;
                    a.MsProducts.InsertOnSubmit(b);
                    a.SubmitChanges();
                }
                MessageBox.Show("Completed Save Data!");
                f.loadData();
                this.Close();
            }
            
        }

        private bool validate()
        {
            if (string.IsNullOrEmpty(lblname.Text) || string.IsNullOrEmpty(cbcate.Text) || string.IsNullOrEmpty(lblprice.Text))
            {
                MessageBox.Show("All must be filled");
                return false;
            }
            else if (lblname.Text.Length < 5 || lblname.Text.Length > 25)
            {
                MessageBox.Show("Name must be 5 – 25 characters");
                return false;
            }
            else if (!int.TryParse(lblprice.Text, out _))
            {
                MessageBox.Show("Price only accept number");
                return false;

            }
            else if (numstock.Value < 1 || numstock.Value > 1000)
            {
                MessageBox.Show("Stock must be minimum 1 and maximum 1000");
                return false;

            }
            else if (cbcate.SelectedIndex == -1)
            {
                MessageBox.Show("Invalid category");
                return false;

            }
            else
            {
                return true;
            }
        }
    }
}
