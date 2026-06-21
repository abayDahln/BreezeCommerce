namespace BreezeCommerce
{
    partial class UserControl1
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblcate = new System.Windows.Forms.Label();
            this.lblname = new System.Windows.Forms.Label();
            this.lblprice = new System.Windows.Forms.Label();
            this.btnadd = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblcate
            // 
            this.lblcate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcate.Location = new System.Drawing.Point(18, 20);
            this.lblcate.Name = "lblcate";
            this.lblcate.Size = new System.Drawing.Size(277, 21);
            this.lblcate.TabIndex = 0;
            this.lblcate.Text = "label1";
            // 
            // lblname
            // 
            this.lblname.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblname.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblname.Location = new System.Drawing.Point(17, 50);
            this.lblname.Name = "lblname";
            this.lblname.Size = new System.Drawing.Size(278, 96);
            this.lblname.TabIndex = 1;
            this.lblname.Text = "label2";
            // 
            // lblprice
            // 
            this.lblprice.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblprice.Location = new System.Drawing.Point(17, 158);
            this.lblprice.Name = "lblprice";
            this.lblprice.Size = new System.Drawing.Size(170, 30);
            this.lblprice.TabIndex = 2;
            this.lblprice.Text = "label3";
            this.lblprice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnadd
            // 
            this.btnadd.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnadd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnadd.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnadd.ForeColor = System.Drawing.Color.White;
            this.btnadd.Location = new System.Drawing.Point(196, 158);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(100, 31);
            this.btnadd.TabIndex = 3;
            this.btnadd.Text = "Add Cart";
            this.btnadd.UseVisualStyleBackColor = false;
            this.btnadd.Click += new System.EventHandler(this.btnadd_Click);
            // 
            // UserControl1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.Controls.Add(this.btnadd);
            this.Controls.Add(this.lblprice);
            this.Controls.Add(this.lblname);
            this.Controls.Add(this.lblcate);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "UserControl1";
            this.Size = new System.Drawing.Size(313, 208);
            this.ResumeLayout(false);

        }

        #endregion
        public System.Windows.Forms.Label lblcate;
        public System.Windows.Forms.Label lblname;
        public System.Windows.Forms.Label lblprice;
        public System.Windows.Forms.Button btnadd;
    }
}
