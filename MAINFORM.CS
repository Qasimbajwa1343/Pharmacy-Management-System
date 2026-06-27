using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PHARMACY_MANAGMENT_SYSTEM
{

    public partial class MAINFORM : Form
    {
        public MAINFORM()
        {
            InitializeComponent();
        }


        private void btnInventory_Click(object sender, EventArgs e)
        {
            INVENTORYFORM inventoryForm = new INVENTORYFORM();
            inventoryForm.Show();
            this.Hide();
        }


        private void btnPharmacist_Click_1(object sender, EventArgs e)
        {
            PHARMACISTFORM pharmacistForm = new PHARMACISTFORM();
            pharmacistForm.Show();
            this.Hide();
        }

        private void picmainlogo_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

