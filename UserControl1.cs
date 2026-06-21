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
    public partial class UserControl1 : UserControl
    {
        Form5 f;
        int productId;
        public UserControl1(Form5 f, int productId)
        {
            InitializeComponent();
            this.f = f;
            this.productId = productId;
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            Form6 a = new Form6(f, productId);
            a.ShowDialog();
        }

    }
}
