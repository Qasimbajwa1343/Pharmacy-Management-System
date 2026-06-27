namespace PHARMACY_MANAGMENT_SYSTEM
{
    partial class PHARMACISTFORM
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label3 = new Label();
            label5 = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            dgvSearchResult = new DataGridView();
            label6 = new Label();
            numSellQuantity = new NumericUpDown();
            btnSell = new Button();
            btnbacktomain = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSearchResult).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSellQuantity).BeginInit();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.LightSkyBlue;
            label3.Font = new Font("Microsoft Sans Serif", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(0, -1);
            label3.Name = "label3";
            label3.Size = new Size(222, 25);
            label3.TabIndex = 1;
            label3.Text = "PHARMACIST FORM";
            label3.TextAlign = ContentAlignment.TopCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(242, 227);
            label5.Name = "label5";
            label5.Size = new Size(118, 20);
            label5.TabIndex = 5;
            label5.Text = "Search Medicine";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(448, 223);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(120, 23);
            txtSearch.TabIndex = 6;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.Teal;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(657, 227);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(119, 24);
            btnSearch.TabIndex = 7;
            btnSearch.Text = "SEARCH";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // dgvSearchResult
            // 
            dgvSearchResult.BackgroundColor = Color.White;
            dgvSearchResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSearchResult.Location = new Point(339, -1);
            dgvSearchResult.Name = "dgvSearchResult";
            dgvSearchResult.ReadOnly = true;
            dgvSearchResult.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSearchResult.Size = new Size(449, 128);
            dgvSearchResult.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(249, 335);
            label6.Name = "label6";
            label6.Size = new Size(111, 20);
            label6.TabIndex = 9;
            label6.Text = "Quantity to Sell";
            // 
            // numSellQuantity
            // 
            numSellQuantity.Location = new Point(448, 339);
            numSellQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSellQuantity.Name = "numSellQuantity";
            numSellQuantity.Size = new Size(120, 23);
            numSellQuantity.TabIndex = 10;
            numSellQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnSell
            // 
            btnSell.BackColor = Color.Teal;
            btnSell.FlatStyle = FlatStyle.Flat;
            btnSell.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSell.ForeColor = Color.White;
            btnSell.Location = new Point(657, 337);
            btnSell.Name = "btnSell";
            btnSell.Size = new Size(119, 23);
            btnSell.TabIndex = 11;
            btnSell.Text = "SELL";
            btnSell.UseVisualStyleBackColor = false;
            btnSell.Click += btnSell_Click;
            // 
            // btnbacktomain
            // 
            btnbacktomain.BackColor = Color.Red;
            btnbacktomain.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnbacktomain.Location = new Point(339, 429);
            btnbacktomain.Name = "btnbacktomain";
            btnbacktomain.Size = new Size(184, 35);
            btnbacktomain.TabIndex = 23;
            btnbacktomain.Text = "BACK TO MAIN";
            btnbacktomain.UseVisualStyleBackColor = false;
            btnbacktomain.Click += btnBackToMain_Click;
            // 
            // PHARMACISTFORM
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MintCream;
            ClientSize = new Size(800, 537);
            Controls.Add(btnbacktomain);
            Controls.Add(btnSell);
            Controls.Add(numSellQuantity);
            Controls.Add(label6);
            Controls.Add(dgvSearchResult);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(label5);
            Controls.Add(label3);
            Name = "PHARMACISTFORM";
            Text = "PHARMACIST MODULE";
            Load += PHARMACISTFORM_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSearchResult).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSellQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label label3;
        private Label label4;
        private Label label1;
        private Label label2;
        private Label label5;
        private TextBox txtSearch;
        private Button btnSearch;
        private DataGridView dgvSearchResult;
        private Label label6;
        private NumericUpDown numSellQuantity;
        private Button btnSell;
        private Button btnbacktomain;
    }
}