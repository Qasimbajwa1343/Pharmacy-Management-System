using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;






namespace PHARMACY_MANAGMENT_SYSTEM



{

    public partial class INVENTORYFORM : Form
    {
 private OleDbConnection con;
        private string connectionString = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PharmacyDB.accdb")}";


        //private string connectionString;








        public INVENTORYFORM()
        {
            InitializeComponent();



            //connString = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PharmacyDB.accdb")}";
            //con = new OleDbConnection(connString);
            con = new OleDbConnection(connectionString);


            this.Load += InventoryForm_Load;
        }






        private void LoadInventory()
        {
            try
            {
                if (con.State != ConnectionState.Open)
                    con.Open();

                OleDbDataAdapter da = new OleDbDataAdapter("SELECT * FROM INVENTORY", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvinventory.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }



        private void InventoryForm_Load(object sender, EventArgs e)
        {
            LoadInventory();

        }







        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {


        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (con.State != ConnectionState.Open)
                    con.Open();

                string query = "INSERT INTO INVENTORY (Name, Category, Quantity, Price, PillsPerLeaf, LeafsPerBox, ExpiryDate) " +
                               "VALUES (@Name, @Category, @Quantity, @Price, @PillsPerLeaf, @LeafsPerBox, @ExpiryDate)";

                OleDbCommand cmd = new OleDbCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", textname.Text);
                cmd.Parameters.AddWithValue("@Category", textcategory.Text);
                cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32(textquantity.Text));
                cmd.Parameters.AddWithValue("@Price", Convert.ToDecimal(textpriceperunit.Text));
                cmd.Parameters.AddWithValue("@PillsPerLeaf", Convert.ToInt32(textpillsperleaf.Text));
                cmd.Parameters.AddWithValue("@LeafsPerBox", Convert.ToInt32(textleafperbox.Text));
                cmd.Parameters.AddWithValue("@ExpiryDate", DateTime.Parse("31-12-2025"));

                cmd.ExecuteNonQuery();
                MessageBox.Show("Medicine added successfully.");
                ViewAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }


        private void ViewAllData()
        {
            try
            {
                if (con.State != ConnectionState.Open)
                    con.Open();

                string query = "SELECT * FROM INVENTORY";
                OleDbDataAdapter adapter = new OleDbDataAdapter(query, con);
                DataTable table = new DataTable();
                adapter.Fill(table);
                dgvinventory.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }


        private void btnViewAll_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "SELECT * FROM Inventory";  // Table name
                OleDbDataAdapter adapter = new OleDbDataAdapter(query, con);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvinventory.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }



        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvinventory.CurrentRow != null)
            {
                int selectedId = Convert.ToInt32(dgvinventory.CurrentRow.Cells["ID"].Value);

                try
                {
                    if (con.State != ConnectionState.Open)
                        con.Open();

                    string query = "UPDATE INVENTORY SET Name = @Name, Category = @Category, Quantity = @Quantity, " +
                                   "Price = @Price, PillsPerLeaf = @PillsPerLeaf, LeafsPerBox = @LeafsPerBox, ExpiryDate = @ExpiryDate " +
                                   "WHERE ID = @ID";

                    OleDbCommand cmd = new OleDbCommand(query, con);
                    cmd.Parameters.AddWithValue("@Name", textname.Text);
                    cmd.Parameters.AddWithValue("@Category", textcategory.Text);
                    cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32(textquantity.Text));
                    cmd.Parameters.AddWithValue("@Price", Convert.ToDecimal(textpriceperunit.Text));
                    cmd.Parameters.AddWithValue("@PillsPerLeaf", Convert.ToInt32(textpillsperleaf.Text));
                    cmd.Parameters.AddWithValue("@LeafsPerBox", Convert.ToInt32(textleafperbox.Text));
                    cmd.Parameters.AddWithValue("@ExpiryDate", DateTime.Parse("31-12-2025"));
                    cmd.Parameters.AddWithValue("@ID", selectedId);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Record updated successfully.");
                        LoadInventory();
                    }
                    else
                    {
                        MessageBox.Show("Update failed. Record not found.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    if (con.State == ConnectionState.Open)
                        con.Close();
                }
            }
            else
            {
                MessageBox.Show("Please select a record to update.");
            }
        }


        private void dptexpiry_ValueChanged(object sender, EventArgs e)
        {

        }


        int selectedId = -1;

        private void dgvinventory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvinventory.Rows[e.RowIndex];
                selectedId = Convert.ToInt32(row.Cells["ID"].Value); // Make sure 'ID' is the exact column name
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Please select a row to delete.");
                return;
            }

            try
            {
                if (con.State != ConnectionState.Open)
                    con.Open();

                string query = "DELETE FROM INVENTORY WHERE ID = ?";
                OleDbCommand cmd = new OleDbCommand(query, con);
                cmd.Parameters.AddWithValue("?", selectedId);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Record deleted successfully.");
                LoadInventory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }


        private void btnBackToMain_Click(object sender, EventArgs e)
        {
            MAINFORM main = new MAINFORM();
            main.Show();
            this.Close();
        }

        private void textname_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
