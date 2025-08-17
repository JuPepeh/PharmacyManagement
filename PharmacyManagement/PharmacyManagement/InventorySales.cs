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
    public partial class InventorySales : Form
    {
        string connectionString = "Data Source=LAPTOP-TGTUSV31\\SQLEXPRESS;Initial Catalog=Pharmacistdb;Integrated Security=True;Encrypt=False;";

        public InventorySales()
        {
            InitializeComponent();
            
        }


        private void back_Click(object sender, EventArgs e)
        {

            this.Hide();
            PharmacistDashboard dashboard = new PharmacistDashboard();
            dashboard.Show();


        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void InventorySales_Load(object sender, EventArgs e)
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
}
