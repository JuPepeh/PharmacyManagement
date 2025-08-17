using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace PharmacyManagement
{
    public partial class ReceivingLists : Form
    {
        string connectionString = "Data Source=LAPTOP-TGTUSV31\\SQLEXPRESS;Initial Catalog=Pharmacistdb;Integrated Security=True;Encrypt=False;";




        public ReceivingLists()
        {
            InitializeComponent();
            
        }

        // Initializes the DataGridView columns
      
        private void LoadReceivingList()
        {
            
        }
        private void referenceNumBox_TextChanged(object sender, EventArgs e)
        {
            // Auto-formatting or validation logic (if needed)
        }

        private void ProductNameBox_TextChanged(object sender, EventArgs e)
        {
            // Auto-formatting or validation logic (if needed)
        }

        private void QuantityBox_TextChanged(object sender, EventArgs e)
        {
            // Ensure only numeric values are entered
            if (!int.TryParse(QuantityBox.Text, out _))
            {
                QuantityBox.Text = "";
            }
        }

        private void generic_CheckedChanged(object sender, EventArgs e)
        {
            if (generic.Checked)
            {
                branded.Checked = false; // Ensure only one is checked
            }
        }

        private void branded_CheckedChanged(object sender, EventArgs e)
        {
            if (branded.Checked)
            {
                generic.Checked = false; // Ensure only one is checked
            }
        }

        private void SupplierBox_TextChanged(object sender, EventArgs e)
        {
            // Auto-formatting or validation logic (if needed)
        }

        private void addMedicineBtn_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "INSERT INTO ReceivingListTable (ReferenceNumber, ProductName, Quantity, Quality, Supplier, Price) VALUES (@ReferenceNumber, @ProductName, @Quantity, @Quality, @Supplier, @Price)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                  
                    cmd.Parameters.AddWithValue("@ReferenceNumber", referenceNumBox.Text);
                    cmd.Parameters.AddWithValue("@ProductName", ProductNameBox.Text);
                    cmd.Parameters.AddWithValue("@Quantity", QuantityBox.Text);
                    cmd.Parameters.AddWithValue("@Quality", generic.Checked ? "Generic" : "Branded");
                    cmd.Parameters.AddWithValue("@Supplier", SupplierBox.Text);
                    cmd.Parameters.AddWithValue("@Price", PriceTxtBox.Text);

                    cmd.ExecuteNonQuery();
                }
            }
           
            MessageBox.Show("Medicine added to inventory.");

            this.Hide();
            ReceivingLists receive = new ReceivingLists();
            receive.Show();

        }



        private void ClearInputFields()
        {
            referenceNumBox.Text = "";
            ProductNameBox.Text = "";
            QuantityBox.Text = "";
            SupplierBox.Text = "";
            generic.Checked = false;
            branded.Checked = false;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // You can add functionality here if needed, such as editing or deleting a row
        }

        private void back_Click(object sender, EventArgs e)
        {
            this.Hide();
            PharmacistDashboard dashboard = new PharmacistDashboard();
            dashboard.Show();
            
        }

        private void ReceivingLists_Load(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "SELECT * FROM ReceivingListTable";
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt; // Update DataGridView
                }
            }
        }


    }

    // Data model for storing received medicines
    
}
