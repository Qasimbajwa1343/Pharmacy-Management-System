namespace PHARMACY_MANAGMENT_SYSTEM
{
    partial class INVENTORYFORM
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
            label4 = new Label();
            textname = new TextBox();
            textcategory = new TextBox();
            textquantity = new TextBox();
            textpriceperunit = new TextBox();
            textpillsperleaf = new TextBox();
            textleafperbox = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            btnadd = new Button();
            btnviewall = new Button();
            btndel = new Button();
            btnupdate = new Button();
            dgvinventory = new DataGridView();
            dptexpiry = new DateTimePicker();
            colorDialog1 = new ColorDialog();
            btnbacktomain = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvinventory).BeginInit();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.SteelBlue;
            label4.Dock = DockStyle.Top;
            label4.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(0, 0);
            label4.Name = "label4";
            label4.Size = new Size(334, 25);
            label4.TabIndex = 1;
            label4.Text = "INVENTORY MODULE(ADMIN)";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textname
            // 
            textname.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textname.Location = new Point(481, 190);
            textname.Name = "textname";
            textname.Size = new Size(100, 25);
            textname.TabIndex = 2;
            textname.TextChanged += textname_TextChanged;
            // 
            // textcategory
            // 
            textcategory.Location = new Point(481, 247);
            textcategory.Name = "textcategory";
            textcategory.Size = new Size(100, 23);
            textcategory.TabIndex = 3;
            // 
            // textquantity
            // 
            textquantity.Location = new Point(481, 321);
            textquantity.Name = "textquantity";
            textquantity.Size = new Size(100, 23);
            textquantity.TabIndex = 4;
            // 
            // textpriceperunit
            // 
            textpriceperunit.Location = new Point(481, 383);
            textpriceperunit.Name = "textpriceperunit";
            textpriceperunit.Size = new Size(100, 23);
            textpriceperunit.TabIndex = 5;
            // 
            // textpillsperleaf
            // 
            textpillsperleaf.Location = new Point(481, 440);
            textpillsperleaf.Name = "textpillsperleaf";
            textpillsperleaf.Size = new Size(100, 23);
            textpillsperleaf.TabIndex = 6;
            // 
            // textleafperbox
            // 
            textleafperbox.Location = new Point(481, 519);
            textleafperbox.Name = "textleafperbox";
            textleafperbox.Size = new Size(100, 23);
            textleafperbox.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(221, 190);
            label5.Name = "label5";
            label5.Size = new Size(104, 15);
            label5.TabIndex = 9;
            label5.Text = "MEDICINE NAME :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(221, 250);
            label6.Name = "label6";
            label6.Size = new Size(71, 15);
            label6.TabIndex = 10;
            label6.Text = "CATEGORY :";
            label6.Click += label6_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(221, 383);
            label7.Name = "label7";
            label7.Size = new Size(96, 15);
            label7.TabIndex = 11;
            label7.Text = "PRICE PER UNIT :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(221, 321);
            label8.Name = "label8";
            label8.Size = new Size(69, 15);
            label8.TabIndex = 12;
            label8.Text = "QUANTITY :";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(221, 448);
            label9.Name = "label9";
            label9.Size = new Size(96, 15);
            label9.TabIndex = 13;
            label9.Text = "PILLS PER STRIP :";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(221, 527);
            label10.Name = "label10";
            label10.Size = new Size(91, 15);
            label10.TabIndex = 14;
            label10.Text = "STRIP PER BOX :";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(221, 592);
            label11.Name = "label11";
            label11.Size = new Size(80, 15);
            label11.TabIndex = 15;
            label11.Text = "EXPIRY DATE :";
            // 
            // btnadd
            // 
            btnadd.BackColor = Color.Teal;
            btnadd.FlatStyle = FlatStyle.Flat;
            btnadd.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnadd.ForeColor = Color.White;
            btnadd.Location = new Point(141, 667);
            btnadd.Name = "btnadd";
            btnadd.Size = new Size(131, 34);
            btnadd.TabIndex = 16;
            btnadd.Text = "ADD MEDICINE";
            btnadd.UseVisualStyleBackColor = false;
            btnadd.Click += btnAdd_Click;
            // 
            // btnviewall
            // 
            btnviewall.BackColor = Color.Teal;
            btnviewall.FlatStyle = FlatStyle.Flat;
            btnviewall.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnviewall.ForeColor = Color.White;
            btnviewall.Location = new Point(732, 667);
            btnviewall.Name = "btnviewall";
            btnviewall.Size = new Size(131, 34);
            btnviewall.TabIndex = 17;
            btnviewall.Text = "VIEW ALL";
            btnviewall.UseVisualStyleBackColor = false;
            btnviewall.Click += btnViewAll_Click;
            // 
            // btndel
            // 
            btndel.BackColor = Color.Teal;
            btndel.FlatStyle = FlatStyle.Flat;
            btndel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btndel.ForeColor = Color.White;
            btndel.Location = new Point(530, 667);
            btndel.Name = "btndel";
            btndel.Size = new Size(131, 34);
            btndel.TabIndex = 18;
            btndel.Text = "DELETE";
            btndel.UseVisualStyleBackColor = false;
            btndel.Click += btnDelete_Click;
            // 
            // btnupdate
            // 
            btnupdate.BackColor = Color.Teal;
            btnupdate.FlatStyle = FlatStyle.Flat;
            btnupdate.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnupdate.ForeColor = Color.White;
            btnupdate.Location = new Point(332, 667);
            btnupdate.Name = "btnupdate";
            btnupdate.Size = new Size(131, 34);
            btnupdate.TabIndex = 19;
            btnupdate.Text = "UPDATE";
            btnupdate.UseVisualStyleBackColor = false;
            btnupdate.Click += btnUpdate_Click;
            // 
            // dgvinventory
            // 
            dgvinventory.AllowUserToAddRows = false;
            dgvinventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvinventory.BackgroundColor = Color.White;
            dgvinventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvinventory.GridColor = Color.LightGray;
            dgvinventory.Location = new Point(614, 115);
            dgvinventory.Name = "dgvinventory";
            dgvinventory.ReadOnly = true;
            dgvinventory.RowHeadersVisible = false;
            dgvinventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvinventory.Size = new Size(294, 291);
            dgvinventory.TabIndex = 20;
            dgvinventory.CellClick += dgvinventory_CellClick;
            // 
            // dptexpiry
            // 
            dptexpiry.CalendarTitleBackColor = Color.Blue;
            dptexpiry.Location = new Point(481, 586);
            dptexpiry.Name = "dptexpiry";
            dptexpiry.Size = new Size(100, 23);
            dptexpiry.TabIndex = 21;
            dptexpiry.Value = new DateTime(2025, 6, 10, 22, 6, 54, 0);
            dptexpiry.ValueChanged += dptexpiry_ValueChanged;
            // 
            // btnbacktomain
            // 
            btnbacktomain.BackColor = Color.Red;
            btnbacktomain.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnbacktomain.Location = new Point(780, -2);
            btnbacktomain.Name = "btnbacktomain";
            btnbacktomain.Size = new Size(184, 34);
            btnbacktomain.TabIndex = 22;
            btnbacktomain.Text = "BACK TO MAIN";
            btnbacktomain.UseVisualStyleBackColor = false;
            btnbacktomain.Click += btnBackToMain_Click;
            // 
            // INVENTORYFORM
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MintCream;
            ClientSize = new Size(964, 741);
            Controls.Add(btnbacktomain);
            Controls.Add(dptexpiry);
            Controls.Add(dgvinventory);
            Controls.Add(btnupdate);
            Controls.Add(btndel);
            Controls.Add(btnviewall);
            Controls.Add(btnadd);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(textleafperbox);
            Controls.Add(textpillsperleaf);
            Controls.Add(textpriceperunit);
            Controls.Add(textquantity);
            Controls.Add(textcategory);
            Controls.Add(textname);
            Controls.Add(label4);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "INVENTORYFORM";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "INVENTORY MODULE";
            Load += InventoryForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvinventory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpmembers;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label4;
        private TextBox textname;
        private TextBox textcategory;
        private TextBox textquantity;
        private TextBox textpriceperunit;
        private TextBox textpillsperleaf;
        private TextBox textleafperbox;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Button btnadd;
        private Button btnviewall;
        private Button btndel;
        private Button btnupdate;
        private DataGridView dgvinventory;
        private DateTimePicker dptexpiry;
        private ColorDialog colorDialog1;
        private Button btnbacktomain;
    }
}
