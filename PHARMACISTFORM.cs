using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;

using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PHARMACY_MANAGMENT_SYSTEM
{
    public partial class PHARMACISTFORM : Form
    {
        string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Application.StartupPath + "\\Pharmacydb.accdb";
        OleDbConnection con;

        public PHARMACISTFORM()
        {
            InitializeComponent();
            con = new OleDbConnection(connectionString);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void PHARMACISTFORM_Load(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (OleDbConnection tempCon = new OleDbConnection(con.ConnectionString))

            {
                try
                {
                    con.Open();
                    string query = "SELECT * FROM INVENTORY WHERE Name LIKE @SearchText";
                    OleDbCommand cmd = new OleDbCommand(query, con);
                    cmd.Parameters.AddWithValue("@SearchText", "%" + txtSearch.Text + "%");

                    OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvSearchResult.DataSource = dt;

                    if (dt.Rows.Count == 0)
                        MessageBox.Show("No results found.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }


        private void btnSell_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvSearchResult.CurrentRow != null)
                {
                    int medicineID = Convert.ToInt32(dgvSearchResult.CurrentRow.Cells["ID"].Value);
                    int sellQuantity = Convert.ToInt32(numSellQuantity.Value);

                    using (OleDbConnection conSell = new OleDbConnection(
                        $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PharmacyDB.accdb")}"))
                    {
                        conSell.Open();

                        // 1. Check current quantity
                        string checkQuery = "SELECT Quantity FROM INVENTORY WHERE ID = @ID";
                        using (OleDbCommand checkCmd = new OleDbCommand(checkQuery, conSell))
                        {
                            checkCmd.Parameters.AddWithValue("@ID", medicineID);
                            object result = checkCmd.ExecuteScalar();

                            if (result != null && int.TryParse(result.ToString(), out int currentQty))
                            {
                                if (currentQty >= sellQuantity)
                                {
                                    int updatedQty = currentQty - sellQuantity;

                                    // 2. Update new quantity
                                    string updateQuery = "UPDATE INVENTORY SET Quantity = @Quantity WHERE ID = @ID";
                                    using (OleDbCommand updateCmd = new OleDbCommand(updateQuery, conSell))
                                    {
                                        updateCmd.Parameters.AddWithValue("@Quantity", updatedQty);
                                        updateCmd.Parameters.AddWithValue("@ID", medicineID);
                                        updateCmd.ExecuteNonQuery();
                                        MessageBox.Show("Sale successful.");
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Not enough quantity in stock.");
                                }
                            }
                            else
                            {
                                MessageBox.Show("Medicine not found.");
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select a medicine to sell.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void btnBackToMain_Click(object sender, EventArgs e)
        {
            MAINFORM main = new MAINFORM();
            main.Show();
            this.Close(); 
        }

    }
}

