namespace bt_buoi3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            them = new Button();
            sua = new Button();
            xoa = new Button();
            txtHo = new TextBox();
            txtTen = new TextBox();
            txtsdt = new TextBox();
            listView1 = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            SuspendLayout();
            // 
            // them
            // 
            them.Location = new Point(456, 346);
            them.Name = "them";
            them.Size = new Size(94, 29);
            them.TabIndex = 0;
            them.Text = "Thêm";
            them.UseVisualStyleBackColor = true;
            them.Click += them_Click;
            // 
            // sua
            // 
            sua.Location = new Point(573, 346);
            sua.Name = "sua";
            sua.Size = new Size(94, 29);
            sua.TabIndex = 0;
            sua.Text = "Sửa";
            sua.UseVisualStyleBackColor = true;
            sua.Click += sua_Click;
            // 
            // xoa
            // 
            xoa.Location = new Point(682, 346);
            xoa.Name = "xoa";
            xoa.Size = new Size(94, 29);
            xoa.TabIndex = 0;
            xoa.Text = "Xóa";
            xoa.UseVisualStyleBackColor = true;
            xoa.Click += xoa_Click;
            // 
            // txtHo
            // 
            txtHo.Location = new Point(573, 112);
            txtHo.Name = "txtHo";
            txtHo.Size = new Size(125, 27);
            txtHo.TabIndex = 1;
            // 
            // txtTen
            // 
            txtTen.Location = new Point(573, 183);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(125, 27);
            txtTen.TabIndex = 1;
            // 
            // txtsdt
            // 
            txtsdt.Location = new Point(573, 256);
            txtsdt.Name = "txtsdt";
            txtsdt.Size = new Size(125, 27);
            txtsdt.TabIndex = 1;
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3 });
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(44, 28);
            listView1.Name = "listView1";
            listView1.Size = new Size(449, 284);
            listView1.Sorting = SortOrder.Ascending;
            listView1.TabIndex = 2;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Ho";
            columnHeader1.Width = 150;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Ten";
            columnHeader2.TextAlign = HorizontalAlignment.Center;
            columnHeader2.Width = 150;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "SDT";
            columnHeader3.TextAlign = HorizontalAlignment.Center;
            columnHeader3.Width = 150;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(listView1);
            Controls.Add(txtsdt);
            Controls.Add(txtTen);
            Controls.Add(txtHo);
            Controls.Add(xoa);
            Controls.Add(sua);
            Controls.Add(them);
            Name = "Form1";
            Text = "Them_Sua_xoa";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button them;
        private Button sua;
        private Button xoa;
        private TextBox txtHo;
        private TextBox txtTen;
        private TextBox txtsdt;
        private ListView listView1;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
    }
}
