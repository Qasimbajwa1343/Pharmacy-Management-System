namespace PHARMACY_MANAGMENT_SYSTEM
{
    partial class MAINFORM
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
      

        public void MainForm()
        {
            InitializeComponent();

         
            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximumSize = this.Size;
            this.MinimumSize = this.Size;
            this.WindowState = FormWindowState.Normal;

          
            this.StartPosition = FormStartPosition.CenterScreen;
        }


        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbltitle = new Label();
            btninventory = new Button();
            btnPharmacist = new Button();
            picmainlogo = new PictureBox();
            grpmembers = new GroupBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)picmainlogo).BeginInit();
            grpmembers.SuspendLayout();
            SuspendLayout();
            // 
            // lbltitle
            // 
            lbltitle.AutoSize = true;
            lbltitle.BackColor = SystemColors.ButtonHighlight;
            lbltitle.BorderStyle = BorderStyle.FixedSingle;
            lbltitle.FlatStyle = FlatStyle.System;
            lbltitle.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltitle.Location = new Point(222, 171);
            lbltitle.Name = "lbltitle";
            lbltitle.Size = new Size(411, 27);
            lbltitle.TabIndex = 0;
            lbltitle.Text = "PHARMACY MANAGEMENT SYSTEM";
            lbltitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // btninventory
            // 
            btninventory.BackColor = Color.DodgerBlue;
            btninventory.FlatStyle = FlatStyle.Flat;
            btninventory.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btninventory.ForeColor = Color.White;
            btninventory.Location = new Point(207, 307);
            btninventory.Name = "btninventory";
            btninventory.Padding = new Padding(10, 0, 0, 0);
            btninventory.Size = new Size(174, 44);
            btninventory.TabIndex = 1;
            btninventory.Text = "INVENTORY MODULE";
            btninventory.UseVisualStyleBackColor = false;
            btninventory.Click += btnInventory_Click;
            // 
            // btnPharmacist
            // 
            btnPharmacist.BackColor = Color.DodgerBlue;
            btnPharmacist.FlatStyle = FlatStyle.Flat;
            btnPharmacist.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPharmacist.ForeColor = Color.White;
            btnPharmacist.Location = new Point(462, 307);
            btnPharmacist.Name = "btnPharmacist";
            btnPharmacist.Padding = new Padding(10, 0, 0, 0);
            btnPharmacist.Size = new Size(177, 44);
            btnPharmacist.TabIndex = 2;
            btnPharmacist.Text = "PHARMACIST MODULE";
            btnPharmacist.UseVisualStyleBackColor = false;
            btnPharmacist.Click += btnPharmacist_Click_1;
            // 
            // picmainlogo
            // 
            picmainlogo.Image = Properties.Resources._7514751;
            picmainlogo.InitialImage = Properties.Resources._7514751;
            picmainlogo.Location = new Point(362, 51);
            picmainlogo.Name = "picmainlogo";
            picmainlogo.Size = new Size(112, 117);
            picmainlogo.SizeMode = PictureBoxSizeMode.Zoom;
            picmainlogo.TabIndex = 3;
            picmainlogo.TabStop = false;
            picmainlogo.Click += picmainlogo_Click;
            // 
            // grpmembers
            // 
            grpmembers.BackColor = Color.Silver;
            grpmembers.Controls.Add(label3);
            grpmembers.Controls.Add(label2);
            grpmembers.Controls.Add(label1);
            grpmembers.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpmembers.Location = new Point(2, -1);
            grpmembers.Name = "grpmembers";
            grpmembers.Size = new Size(284, 98);
            grpmembers.TabIndex = 4;
            grpmembers.TabStop = false;
            grpmembers.Text = "Group Members GRP (17)";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(6, 67);
            label3.Name = "label3";
            label3.Size = new Size(272, 15);
            label3.TabIndex = 2;
            label3.Text = "ABDULLAH  - BSSE - E2 - 2023-ag-10354\r\n";
            label3.TextAlign = ContentAlignment.TopCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(3, 43);
            label2.Name = "label2";
            label2.Size = new Size(242, 15);
            label2.TabIndex = 1;
            label2.Text = "MAJID  - BSSE - E2 - 2023-ag-10399";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(3, 19);
            label1.Name = "label1";
            label1.Size = new Size(244, 15);
            label1.TabIndex = 0;
            label1.Text = "QASIM  - BSSE - E2 - 2023-ag-10428";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // MAINFORM
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(220, 240, 255);
            ClientSize = new Size(800, 450);
            Controls.Add(grpmembers);
            Controls.Add(picmainlogo);
            Controls.Add(btnPharmacist);
            Controls.Add(btninventory);
            Controls.Add(lbltitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "MAINFORM";
            Text = "MAINFORM";
            ((System.ComponentModel.ISupportInitialize)picmainlogo).EndInit();
            grpmembers.ResumeLayout(false);
            grpmembers.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbltitle;
        private Button btninventory;
        private Button btnPharmacist;
        private PictureBox picmainlogo;
        private GroupBox grpmembers;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}