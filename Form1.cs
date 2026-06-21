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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void btnlogin_Click(object sender, EventArgs e)
        {
            var a = new DataClasses1DataContext();
            var b = a.MsUserAuths.Where(x => x.Email == tbemail.Text && x.Password == tbpw.Text).FirstOrDefault();

            if (b == null)
            {
                MessageBox.Show("Invalid credentials");
                return;
            }
            Class1.userID = b.Id;
            Class1.email = b.Email;
            Class1.fullname = b.FullName;
            Class1.role = b.Role;


            if (b.Role == 'A')
            {
                Form2 f = new Form2();
                f.Show();
                this.Hide();
            }
            else
            {
                Form5 f = new Form5();
                f.Show();
                this.Hide();
            }
        }
    }
}
